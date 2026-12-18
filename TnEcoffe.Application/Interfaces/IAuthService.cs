using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Dtos.Identity;

namespace TnEcoffe.Application.Interfaces;

public interface IAuthService
{
    Task<SetupStatusDto> GetSetupStatusAsync(CancellationToken ct = default);

    Task<AuthSession> SetupAsync(SetupRequest request, CancellationToken ct = default);

    Task<AuthSession> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task<AuthSession> RefreshAsync(string? refreshToken, CancellationToken ct = default);

    Task LogoutAsync(string? refreshToken, CancellationToken ct = default);

    Task<UserProfileDto> GetProfileAsync(CancellationToken ct = default);

    Task<AuthSession> ChangePasswordAsync(ChangePasswordRequest request, string? refreshToken, CancellationToken ct = default);

    Task<bool> IsSessionValidAsync(Guid userId, Guid securityStamp, CancellationToken ct = default);
}
