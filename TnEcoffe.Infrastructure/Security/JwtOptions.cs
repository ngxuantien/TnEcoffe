using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace TnEcoffe.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const int MinSigningKeyBytes = 32;

    public string Issuer { get; init; } = default!;

    public string Audience { get; init; } = default!;

    public string SigningKey { get; init; } = string.Empty;

    public int AccessTokenMinutes { get; init; } = 15;

    public bool IsValid()
        => !string.IsNullOrWhiteSpace(Issuer)
            && !string.IsNullOrWhiteSpace(Audience)
            && Encoding.UTF8.GetByteCount(SigningKey) >= MinSigningKeyBytes
            && AccessTokenMinutes is > 0 and <= 60;

    public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(SigningKey));
}
