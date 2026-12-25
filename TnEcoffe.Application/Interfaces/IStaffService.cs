using TnEcoffe.Application.Dtos.Identity;

namespace TnEcoffe.Application.Interfaces;

public interface IStaffService
{
    Task<IReadOnlyList<StaffDto>> GetAllAsync(CancellationToken ct = default);

    Task<StaffCredentialsDto> CreateAsync(CreateStaffRequest request, CancellationToken ct = default);

    Task<StaffCredentialsDto> ResetPasswordAsync(Guid id, CancellationToken ct = default);

    Task<StaffDto> LockAsync(Guid id, CancellationToken ct = default);

    Task<StaffDto> UnlockAsync(Guid id, CancellationToken ct = default);
}
