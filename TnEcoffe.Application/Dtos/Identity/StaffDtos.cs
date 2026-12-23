using TnEcoffe.Domain.Enums.Identity;

namespace TnEcoffe.Application.Dtos.Identity;

public sealed record CreateStaffRequest(string FullName, string Email);

public sealed record StaffDto(
    Guid Id,
    string FullName,
    string Email,
    UserRole Role,
    bool IsActive,
    bool MustChangePassword,
    DateTime? LastLoginAt);

public sealed record StaffCredentialsDto(StaffDto Staff, string TemporaryPassword);
