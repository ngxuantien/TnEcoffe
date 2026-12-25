using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Identity;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService auth, IConfiguration configuration) : ControllerBase
{
    private const string RefreshCookie = "tn_admin_rt";
    private const string RefreshCookiePath = "/api/auth";

    [HttpGet("setup-status")]
    public async Task<BaseResponse<SetupStatusDto>> SetupStatus(CancellationToken ct)
        => BaseResponse<SetupStatusDto>.Ok(await auth.GetSetupStatusAsync(ct));

    [HttpPost("setup")]
    [EnableRateLimiting(RateLimits.Auth)]
    public async Task<BaseResponse<AuthResultDto>> Setup(SetupRequest request, CancellationToken ct)
    {
        EnsureTrustedOrigin();
        return SignIn(await auth.SetupAsync(request, ct));
    }

    [HttpPost("login")]
    [EnableRateLimiting(RateLimits.Auth)]
    public async Task<BaseResponse<AuthResultDto>> Login(LoginRequest request, CancellationToken ct)
    {
        EnsureTrustedOrigin();
        return SignIn(await auth.LoginAsync(request, ct));
    }

    [HttpPost("refresh")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<ActionResult<BaseResponse<AuthResultDto>>> Refresh(CancellationToken ct)
    {
        EnsureTrustedOrigin();
        try
        {
            return SignIn(await auth.RefreshAsync(Request.Cookies[RefreshCookie], ct));
        }
        catch (UnauthorizedException ex)
        {
            DeleteRefreshCookie();
            return Unauthorized(BaseResponse.Fail(ex.Code, ex.Message));
        }
    }

    [HttpPost("logout")]
    public async Task<BaseResponse> Logout(CancellationToken ct)
    {
        EnsureTrustedOrigin();
        await auth.LogoutAsync(Request.Cookies[RefreshCookie], ct);
        DeleteRefreshCookie();
        return BaseResponse.Ok();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<BaseResponse<UserProfileDto>> Me(CancellationToken ct)
        => BaseResponse<UserProfileDto>.Ok(await auth.GetProfileAsync(ct));

    [Authorize]
    [HttpPost("change-password")]
    [EnableRateLimiting(RateLimits.Auth)]
    public async Task<BaseResponse<AuthResultDto>> ChangePassword(ChangePasswordRequest request, CancellationToken ct)
    {
        EnsureTrustedOrigin();
        return SignIn(await auth.ChangePasswordAsync(request, Request.Cookies[RefreshCookie], ct));
    }

    private BaseResponse<AuthResultDto> SignIn(AuthSession session)
    {
        Response.Cookies.Append(RefreshCookie, session.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = RefreshCookiePath,
            IsEssential = true,
            Expires = session.IsPersistent
                ? new DateTimeOffset(DateTime.SpecifyKind(session.RefreshTokenExpiresAt, DateTimeKind.Utc))
                : null,
        });

        return BaseResponse<AuthResultDto>.Ok(
            new AuthResultDto(session.AccessToken, session.AccessTokenExpiresAt, session.User));
    }

    private void DeleteRefreshCookie()
        => Response.Cookies.Delete(RefreshCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = RefreshCookiePath,
        });

    private void EnsureTrustedOrigin()
    {
        var origin = Request.Headers.Origin.ToString();
        if (string.IsNullOrEmpty(origin))
            return;

        var allowed = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        var self = $"{Request.Scheme}://{Request.Host}";

        if (!allowed.Contains(origin, StringComparer.OrdinalIgnoreCase)
            && !string.Equals(origin, self, StringComparison.OrdinalIgnoreCase))
            throw new ForbiddenException("Yêu cầu không đến từ trang quản trị.", ErrorCodes.Auth.OriginNotAllowed);
    }
}