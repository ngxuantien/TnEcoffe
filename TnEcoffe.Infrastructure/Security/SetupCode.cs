using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TnEcoffe.Application.Abstractions.Security;
using TnEcoffe.Domain.Entities.Identity;
using TnEcoffe.Infrastructure.Persistence;

namespace TnEcoffe.Infrastructure.Security;

internal sealed class SetupCode : ISetupCode
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int Length = 8;

    private readonly string value = RandomNumberGenerator.GetString(Alphabet, Length);

    public string Display => $"{value[..4]}-{value[4..]}";

    public bool Matches(string? code)
    {
        var entered = (code ?? string.Empty).Replace("-", string.Empty).Replace(" ", string.Empty).ToUpperInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(entered),
            Encoding.UTF8.GetBytes(value));
    }
}

public static class SetupCodeStartup
{
    public static async Task LogSetupCodeIfNeededAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (await db.Set<User>().AnyAsync())
            return;

        var code = scope.ServiceProvider.GetRequiredService<SetupCode>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Setup");
        logger.LogWarning("Chưa có tài khoản chủ quán. Mã cài đặt: {SetupCode}", code.Display);
    }
}
