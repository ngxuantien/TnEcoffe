using TnEcoffe.Domain.Entities.Identity;

namespace TnEcoffe.Application.Abstractions.Security;

public sealed record AccessToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    AccessToken CreateAccessToken(User user);

    string CreateRefreshToken();

    string HashRefreshToken(string refreshToken);
}
