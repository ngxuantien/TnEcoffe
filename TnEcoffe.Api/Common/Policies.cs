using TnEcoffe.Application.Common.Security;

namespace TnEcoffe.Api.Common;

public static class Policies
{
    public const string Owner = "owner";

    public static IServiceCollection AddAppPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(Owner, policy => policy
                .RequireRole(AppRoles.Owner)
                .RequireAssertion(context => !context.User.HasClaim(c => c.Type == AuthClaims.PasswordChangeRequired)));

        return services;
    }
}
