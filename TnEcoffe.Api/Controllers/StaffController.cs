using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Identity;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Authorize(Policy = Policies.Owner)]
[Route("api/admin/staff")]
public sealed class StaffController(IStaffService staff) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<IReadOnlyList<StaffDto>>> GetAll(CancellationToken ct)
        => BaseResponse<IReadOnlyList<StaffDto>>.Ok(await staff.GetAllAsync(ct));

    [HttpPost]
    public async Task<BaseResponse<StaffCredentialsDto>> Create(CreateStaffRequest request, CancellationToken ct)
        => BaseResponse<StaffCredentialsDto>.Ok(await staff.CreateAsync(request, ct));

    [HttpPost("{id:guid}/reset-password")]
    public async Task<BaseResponse<StaffCredentialsDto>> ResetPassword(Guid id, CancellationToken ct)
        => BaseResponse<StaffCredentialsDto>.Ok(await staff.ResetPasswordAsync(id, ct));

    [HttpPost("{id:guid}/lock")]
    public async Task<BaseResponse<StaffDto>> Lock(Guid id, CancellationToken ct)
        => BaseResponse<StaffDto>.Ok(await staff.LockAsync(id, ct));

    [HttpPost("{id:guid}/unlock")]
    public async Task<BaseResponse<StaffDto>> Unlock(Guid id, CancellationToken ct)
        => BaseResponse<StaffDto>.Ok(await staff.UnlockAsync(id, ct));
}
