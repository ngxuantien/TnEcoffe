using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Abstractions;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Abstractions.Security;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Identity;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Entities.Identity;
using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Application.Services;

internal sealed class AuthService(
    IRepository<User> users,
    IRepository<RefreshToken> refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    ISetupCode setupCode,
    ICurrentUser currentUser,
    TimeProvider clock) : IAuthService
{
    private static readonly TimeSpan PersistentLifetime = TimeSpan.FromDays(30);
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);
    private static readonly TimeSpan RotationGracePeriod = TimeSpan.FromSeconds(30);
    private static readonly SemaphoreSlim SetupLock = new(1, 1);
    private static string? dummyPasswordHash;

    private DateTime Now => clock.GetUtcNow().UtcDateTime;

    public async Task<AuthSession> ChangePasswordAsync(ChangePasswordRequest request, string? refreshToken, CancellationToken ct = default)
    {
        var user = await GetCurrentUserAsync(ct);

        if (!passwordHasher.Verify(user.PasswordHash, request.CurrentPassword))
            throw new BadRequestException("Mật khẩu hiện tại không đúng.", ErrorCodes.Auth.PasswordIncorrect);

        if (string.Equals(request.NewPassword.Trim(), user.Email, StringComparison.OrdinalIgnoreCase))
            throw new BadRequestException("Mật khẩu không được trùng email.", ErrorCodes.Auth.PasswordSameAsEmail);

        var currentToken = await FindRefreshTokenAsync(refreshToken, ct);
        var isPersistent = currentToken is not null && currentToken.UserId == user.Id && currentToken.IsPersistent;
        var now = Now;

        user.ChangePassword(passwordHasher.Hash(request.NewPassword));
        await RevokeTokensAsync(t => t.UserId == user.Id, now, ct);

        var (session, _) = await IssueSessionAsync(user, Guid.CreateVersion7(), isPersistent, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return session;
    }

    public async Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default)
        => ToProfile(await GetCurrentUserAsync(ct));

    public async Task<SetupStatusDto> GetSetupStatusAsync(CancellationToken ct = default)
        => new(!await users.Query().AnyAsync(ct));

    public Task<bool> IsSessionValidAsync(Guid userId, Guid securityStamp, CancellationToken ct = default)
        => users.Query().AnyAsync(u => u.Id == userId && u.IsActive && u.SecurityStamp == securityStamp, ct);

    public async Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = User.NormalizeEmail(request.Email);
        var user = await users.Query().FirstOrDefaultAsync(u => u.Email == email, ct);

        if (user is null)
        {
            passwordHasher.Verify(DummyPasswordHash(), request.Password);
            throw InvalidCredentials();
        }

        var now = Now;
        if (user.IsLocked(now))
            throw new UnauthorizedException(
                "Tài khoản đang tạm khóa do nhập sai mật khẩu nhiều lần. Vui lòng thử lại sau 15 phút.",
                ErrorCodes.Auth.AccountLocked);

        if (!passwordHasher.Verify(user.PasswordHash, request.Password))
        {
            user.RecordFailedLogin(now);
            await unitOfWork.SaveChangesAsync(ct);
            throw InvalidCredentials();
        }

        if (!user.IsActive)
            throw new UnauthorizedException(
                "Tài khoản đã bị khóa. Vui lòng liên hệ chủ quán.",
                ErrorCodes.Auth.AccountDisabled);

        user.RecordSuccessfulLogin(now);
        var (session, _) = await IssueSessionAsync(user, Guid.CreateVersion7(), request.RememberMe, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return session;
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct = default)
    {
        var token = await FindRefreshTokenAsync(refreshToken, ct);
        if (token is null)
            return;

        await RevokeTokensAsync(t => t.FamilyId == token.FamilyId, Now, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<AuthSession> RefreshAsync(string? refreshToken, CancellationToken ct = default)
    {
        var token = await FindRefreshTokenAsync(refreshToken, ct) ?? throw SessionExpired();
        var now = Now;

        if (token.RevokedAt is null)
        {
            if (!token.IsActive(now))
                throw SessionExpired();
        }
        else if (!await IsRotationRaceAsync(token, now, ct))
        {
            await RevokeTokensAsync(t => t.FamilyId == token.FamilyId, now, ct);
            await unitOfWork.SaveChangesAsync(ct);
            throw SessionExpired();
        }

        var user = await users.GetByIdAsync(token.UserId, ct);
        if (user is null || !user.IsActive)
        {
            token.Revoke(now);
            await unitOfWork.SaveChangesAsync(ct);
            throw SessionExpired();
        }

        var (session, next) = await IssueSessionAsync(user, token.FamilyId, token.IsPersistent, ct);
        token.Revoke(now, next.Id);
        await unitOfWork.SaveChangesAsync(ct);
        return session;
    }

    public async Task<AuthSession> SetupAsync(SetupRequest request, CancellationToken ct = default)
    {
        if (!setupCode.Matches(request.SetupCode))
            throw new BadRequestException("Mã cài đặt không đúng", ErrorCodes.Auth.SetupCodeInvalid);
        await SetupLock.WaitAsync(ct);
        try
        {
            if(await users.Query().AnyAsync(ct))
                throw new ConflictException("Hệ thống đã có tài khoản chủ quán", ErrorCodes.Auth.SetupCompleted);
            var owner = new User(
                request.FullName,
                request.Email,
                passwordHasher.Hash(request.Password),
                UserRole.Owner,
                mustChangePassword: false);
            owner.RecordSuccessfulLogin(Now);
            await users.AddAsync(owner, ct);

            var (session, _) = await IssueSessionAsync(owner, Guid.CreateVersion7(), isPersistent: false, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return session;
        }
        finally
        {
            SetupLock.Release();
        }
    }

    private async Task<(AuthSession Session, RefreshToken Token)> IssueSessionAsync(
        User user,
        Guid familyId,
        bool isPersistent,
        CancellationToken ct)
    {
        var rawToken = tokenService.CreateRefreshToken();
        var token = new RefreshToken(
            user.Id,
            tokenService.HashRefreshToken(rawToken),
            familyId,
            isPersistent,
            Now,
            isPersistent ? PersistentLifetime : SessionLifetime);
        await refreshTokens.AddAsync(token, ct);

        var accessToken = tokenService.CreateAccessToken(user);
        var session = new AuthSession(
            accessToken.Token,
            accessToken.ExpiresAt,
            rawToken,
            token.ExpiresAt,
            isPersistent,
            ToProfile(user));

        return (session, token);
    }

    private async Task<RefreshToken?> FindRefreshTokenAsync(string? refreshToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(refreshToken) || refreshToken.Length > 100)
            return null;

        var hash = tokenService.HashRefreshToken(refreshToken);
        return await refreshTokens.Query().FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
    }

    private async Task RevokeTokensAsync(
        System.Linq.Expressions.Expression<Func<RefreshToken, bool>> predicate,
        DateTime now,
        CancellationToken ct)
    {
        var active = await refreshTokens.Query()
            .Where(predicate)
            .Where(t => t.RevokedAt == null)
            .ToListAsync(ct);

        foreach (var token in active)
            token.Revoke(now);
    }

    private async Task<User> GetCurrentUserAsync(CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new UnauthorizedException();
        return await users.GetByIdAsync(userId, ct) ?? throw new UnauthorizedException();
    }

    private string DummyPasswordHash()
        => dummyPasswordHash ??= passwordHasher.Hash(Guid.NewGuid().ToString());

    private static UserProfileDto ToProfile(User user)
        => new(user.Id, user.FullName, user.Email, user.Role, user.MustChangePassword);

    private static UnauthorizedException InvalidCredentials()
        => new("Email hoặc mật khẩu không đúng.", ErrorCodes.Auth.InvalidCredentials);

    private static UnauthorizedException SessionExpired()
        => new("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.", ErrorCodes.Auth.SessionExpired);

    private async Task<bool> IsRotationRaceAsync(RefreshToken token, DateTime now, CancellationToken ct)
    => token.ReplacedById is not null
        && now - token.RevokedAt <= RotationGracePeriod
        && await refreshTokens.Query().AnyAsync(t => t.FamilyId == token.FamilyId && t.RevokedAt == null, ct);
}
