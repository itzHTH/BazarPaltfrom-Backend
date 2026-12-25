using BazarPlatfrom.Api.Authorization.Handlers;
using BazarPlatfrom.Api.Authorization.Policies;
using BazarPlatfrom.Api.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

namespace BazarPlatfrom.Api.Extensions;

public static class AuthorizationServiceExtension
{
    public static IServiceCollection AddAppAuthorization(
        this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, VerifiedMemberHandler>();

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                AuthorizationPolicies.VerifiedActiveMember,
                policy =>
                {
                    policy.RequireAuthenticatedUser();

                    policy.AddRequirements(
                        new VerifiedMemberRequirement());
                });
        });

        return services;
    }
}