using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Abstractions.Security;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Common.Security;
using TnEcoffe.Application.Dtos.Identity;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Entities.Identity;
using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Application.Services;

internal sealed class StaffService(
    IRepository<User> users,
    IRepository<RefreshToken> refreshTokens,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    TimeProvider clock) : IStaffService
{
    public async Task<IReadOnlyList<StaffDto>> GetAllAsync(CancellationToken ct = default)
        => await users.Query()
            .AsNoTracking()
            .OrderByDescending(u => u.Role == UserRole.Owner)
            .ThenBy(u => u.CreatedAt)
            .Select(u => new StaffDto(
                u.Id, u.FullName, u.Email, u.Role, u.IsActive, u.MustChangePassword, u.LastLoginAt))
            .ToListAsync(ct);

    public async Task<StaffCredentialsDto> CreateAsync(CreateStaffRequest request, CancellationToken ct = default)
    {
        var email = User.NormalizeEmail(request.Email);
        if (await users.Query().AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("Email này đã có tài khoản.", ErrorCodes.User.EmailDuplicated);

        var password = TemporaryPassword.Create();
        var staff = new User(
            request.FullName,
            email,
            passwordHasher.Hash(password),
            UserRole.Staff,
            mustChangePassword: true);

        await users.AddAsync(staff, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new StaffCredentialsDto(ToDto(staff), password);
    }

    public async Task<StaffCredentialsDto> ResetPasswordAsync(Guid id, CancellationToken ct = default)
    {
        var staff = await GetStaffAsync(id, ct);
        var password = TemporaryPassword.Create();

        staff.ResetPassword(passwordHasher.Hash(password));
        await RevokeSessionsAsync(staff.Id, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new StaffCredentialsDto(ToDto(staff), password);
    }

    public async Task<StaffDto> LockAsync(Guid id, CancellationToken ct = default)
    {
        var staff = await GetStaffAsync(id, ct);

        staff.Deactivate();
        await RevokeSessionsAsync(staff.Id, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(staff);
    }

    public async Task<StaffDto> UnlockAsync(Guid id, CancellationToken ct = default)
    {
        var staff = await GetStaffAsync(id, ct);

        staff.Activate();
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(staff);
    }

    private async Task<User> GetStaffAsync(Guid id, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Không tìm thấy nhân viên.");

        if (user.Role != UserRole.Staff)
            throw new ForbiddenException(
                "Không thể thao tác trên tài khoản chủ quán.", ErrorCodes.User.OwnerProtected);

        return user;
    }

    private async Task RevokeSessionsAsync(Guid userId, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var active = await refreshTokens.Query()
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);

        foreach (var token in active)
            token.Revoke(now);
    }

    private static StaffDto ToDto(User user)
        => new(user.Id, user.FullName, user.Email, user.Role, user.IsActive, user.MustChangePassword, user.LastLoginAt);
}
