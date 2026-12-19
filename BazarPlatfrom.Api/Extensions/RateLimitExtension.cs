using System.Threading.RateLimiting;
using BazarPlatform.Application.Common;

namespace BazarPlatfrom.Api.Extensions;

public static class RateLimitExtension
{
    public static IServiceCollection AddCustomRateLimit(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            
            options.OnRejected = async (context, token) =>
            {
                var response = ApiResponse<object>.Failure("Error Rate Limit, try Again Later.");
                await context.HttpContext.Response.WriteAsJsonAsync(response, cancellationToken: token);
            };
            
            options.GlobalLimiter =
                PartitionedRateLimiter.Create<HttpContext, string>(
                    httpContext =>
                    {
                        var remoteIpAddress = httpContext.Connection.RemoteIpAddress?.ToString();
                        var partitionKey = !string.IsNullOrEmpty(remoteIpAddress) ? remoteIpAddress : "LocalHostUser";

                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey,
                            _ => new FixedWindowRateLimiterOptions()
                            {
                                PermitLimit = 20,
                                Window = TimeSpan.FromSeconds(10),
                                QueueLimit = 0
                            });
                    });

            options.AddPolicy("AuthPolicy", httpContext =>
            {
                
                var remoteIpAddress = httpContext.Connection.RemoteIpAddress?.ToString();
                var partitionKey = !string.IsNullOrEmpty(remoteIpAddress) ? remoteIpAddress : "LocalHostUser";

                return RateLimitPartition.GetFixedWindowLimiter(partitionKey: partitionKey, factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                });
                
            });
        });
        return services;
    }
}