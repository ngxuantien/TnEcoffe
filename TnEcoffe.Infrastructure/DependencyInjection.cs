using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Abstractions.Security;
using TnEcoffe.Infrastructure.Persistence;
using TnEcoffe.Infrastructure.Persistence.Interceptors;
using TnEcoffe.Infrastructure.Persistence.Repositories;
using TnEcoffe.Infrastructure.Security;

namespace TnEcoffe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Thiếu connection string 'Default'.");

        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<AppDbContext>((sp, options) => options
                .UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", "system"))
                .UseSnakeCaseNamingConvention()
                .AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>()));

        services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => o.IsValid(), $"Cấu hình Jwt không hợp lệ. Jwt:SigningKey phải dài ít nhất {JwtOptions.MinSigningKeyBytes} ký tự, đặt bằng dotnet user-secrets.")
            .ValidateOnStart();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<SetupCode>();
        services.AddSingleton<ISetupCode>(sp => sp.GetRequiredService<SetupCode>());

        return services;
    }
}
