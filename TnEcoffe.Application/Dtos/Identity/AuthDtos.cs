using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Application.Dtos.Identity;

public sealed record SetupStatusDto(bool IsSetupRequired);

public sealed record SetupRequest(string SetupCode, string FullName, string Email, string Password);

public sealed record LoginRequest(string Email, string Password, bool RememberMe);

public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public sealed record UserProfileDto(Guid Id, string FullName, string Email, UserRole Role, bool MustChangePassword);

public sealed record AuthResultDto(string AccessToken, DateTime ExpiresAt, UserProfileDto User);

public sealed record AuthSession(
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    bool IsPersistent,
    UserProfileDto User);
