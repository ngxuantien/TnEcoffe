using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Application.Common.Security;

public static class AuthClaims
{
    public const string Subject = "sub";
    public const string Name = "name";
    public const string Role = "role";
    public const string SecurityStamp = "stamp";
    public const string PasswordChangeRequired = "pwd_change";
}

public static class AppRoles
{
    public const string Owner = "owner";
    public const string Staff = "staff";

    public static string Of(UserRole role) => role switch
    {
        UserRole.Owner => Owner,
        UserRole.Staff => Staff,
        _ => throw new ArgumentOutOfRangeException(nameof(role)),
    };
}
