using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Domain.Entities.Identity;

public sealed class User : AuditableEntity
{
    private const int MaxFailedLogins = 5;
    private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(15);

    public string FullName { get; private set; } = default!;

    public string Email { get; private set; } = default!;

    public string PasswordHash { get; private set; } = default!;

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool MustChangePassword { get; private set; }

    public int FailedLoginCount { get; private set; }

    public DateTime? LockedUntil { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public Guid SecurityStamp { get; private set; } = Guid.NewGuid();

    private User() { }

    public User(string fullName, string email, string passwordHash, UserRole role, bool mustChangePassword)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException(ErrorCodes.User.EmailRequired, "Email không được trống.");

        Rename(fullName);
        Email = NormalizeEmail(email);
        Role = role;
        SetPasswordHash(passwordHash);
        MustChangePassword = mustChangePassword;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    public bool IsLocked(DateTime now) => LockedUntil > now;

    public void Rename(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException(ErrorCodes.User.NameRequired, "Tên không được trống.");

        FullName = fullName.Trim();
    }

    public void RecordFailedLogin(DateTime now)
    {
        if (IsLocked(now))
            return;

        FailedLoginCount++;

        if (FailedLoginCount >= MaxFailedLogins)
        {
            LockedUntil = now.Add(LockDuration);
            FailedLoginCount = 0;
        }
    }

    public void RecordSuccessfulLogin(DateTime now)
    {
        FailedLoginCount = 0;
        LockedUntil = null;
        LastLoginAt = now;
    }

    public void ChangePassword(string passwordHash)
    {
        SetPasswordHash(passwordHash);
        MustChangePassword = false;
        RenewSecurityStamp();
    }

    public void ResetPassword(string temporaryPasswordHash)
    {
        SetPasswordHash(temporaryPasswordHash);
        MustChangePassword = true;
        FailedLoginCount = 0;
        LockedUntil = null;
        RenewSecurityStamp();
    }

    public void ChangeRole(UserRole role)
    {
        if (Role == role)
            return;

        Role = role;
        RenewSecurityStamp();
    }

    public void Deactivate()
    {
        IsActive = false;
        RenewSecurityStamp();
    }

    public void Activate() => IsActive = true;

    private void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException(ErrorCodes.User.PasswordRequired, "Mật khẩu không được trống.");

        PasswordHash = passwordHash;
    }

    private void RenewSecurityStamp() => SecurityStamp = Guid.NewGuid();
}