using System.Threading.RateLimiting;
using TnEcoffe.Domain.Common.Errors;

namespace TnEcoffe.Api.Common;

public static class RateLimits
{
    public const string PublicWrite = "public-write";

    private const int RequestsPerMinute = 20;

    public static IServiceCollection AddPublicRateLimits(this IServiceCollection services)
        => services.AddRateLimiter(options =>
        {
            options.AddPolicy(PublicWrite, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = RequestsPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                }));

            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    BaseResponse.Fail(ErrorCodes.TooManyRequests, "Bạn thao tác quá nhanh, vui lòng thử lại sau một phút."), ct);
            };
        });
}
