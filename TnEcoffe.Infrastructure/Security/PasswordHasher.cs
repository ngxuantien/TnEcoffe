using Microsoft.AspNetCore.Identity;
using TnEcoffe.Domain.Entities.Identity;

namespace TnEcoffe.Infrastructure.Security;

internal sealed class PasswordHasher : Application.Abstractions.Security.IPasswordHasher
{
    private readonly PasswordHasher<User> hasher = new();

    public string Hash(string password) => hasher.HashPassword(null!, password);

    public bool Verify(string passwordHash, string password)
        => hasher.VerifyHashedPassword(null!, passwordHash, password) != PasswordVerificationResult.Failed;
}
