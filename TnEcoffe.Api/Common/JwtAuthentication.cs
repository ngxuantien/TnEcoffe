using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TnEcoffe.Application.Common.Security;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Infrastructure.Security;

namespace TnEcoffe.Api.Common;

public static class JwtAuthentication
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;

                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = jwt.CreateSigningKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = AuthClaims.Name,
                    RoleClaimType = AuthClaims.Role,
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = ValidateSessionAsync,
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        await WriteAsync(context.Response, StatusCodes.Status401Unauthorized, BaseResponse.Fail(
                            ErrorCodes.Unauthorized, "Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại."));
                    },
                    OnForbidden = context => WriteAsync(context.Response, StatusCodes.Status403Forbidden, BaseResponse.Fail(
                        ErrorCodes.Forbidden, "Bạn không có quyền thực hiện thao tác này.")),
                };
            });

        services.AddAuthorization();

        return services;
    }

    private static async Task ValidateSessionAsync(TokenValidatedContext context)
    {
        var principal = context.Principal;
        var isValid = Guid.TryParse(principal?.FindFirst(AuthClaims.Subject)?.Value, out var userId)
            && Guid.TryParse(principal?.FindFirst(AuthClaims.SecurityStamp)?.Value, out var stamp)
            && await context.HttpContext.RequestServices.GetRequiredService<IAuthService>()
                .IsSessionValidAsync(userId, stamp, context.HttpContext.RequestAborted);

        if (!isValid)
            context.Fail("Phiên đăng nhập không còn hiệu lực.");
    }

    private static Task WriteAsync(HttpResponse response, int statusCode, BaseResponse body)
    {
        response.StatusCode = statusCode;
        return response.WriteAsJsonAsync(body);
    }
}