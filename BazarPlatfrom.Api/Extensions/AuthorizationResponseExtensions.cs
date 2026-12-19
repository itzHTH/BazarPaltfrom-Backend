using BazarPlatfrom.Api.Authorization.Handlers;
using Microsoft.AspNetCore.Authorization;

namespace BazarPlatfrom.Api.Extensions;

public static class AuthorizationResponseExtensions
{
    public static IServiceCollection AddAuthorizationResponses(
        this IServiceCollection services)
    {
        services.AddSingleton<
            IAuthorizationMiddlewareResultHandler,
            ApiAuthorizationMiddlewareResultHandler>();

        return services;
    }

}