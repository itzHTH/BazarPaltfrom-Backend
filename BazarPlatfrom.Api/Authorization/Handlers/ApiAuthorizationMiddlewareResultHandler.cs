using BazarPlatform.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;

namespace BazarPlatfrom.Api.Authorization.Handlers;

public class ApiAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new(); // get Default handler

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        // 401 - Authentication failed
        if (authorizeResult.Challenged)
        {
            context.Response.StatusCode =
                StatusCodes.Status401Unauthorized;

            context.Response.Headers["WWW-Authenticate"] = "Bearer";

            var response = ApiResponse<object>.Failure(
                "Authentication is required or the access token is invalid.");

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken: context.RequestAborted);

            return;
        }

        // 403 - Authorization failed
        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode =
                StatusCodes.Status403Forbidden;

            var response = ApiResponse<object>.Failure(
                "You do not have permission to access this resource.");

            await context.Response.WriteAsJsonAsync(
                response,
                cancellationToken: context.RequestAborted);

            return;
        }

        // Default behavior for other results
        await _defaultHandler.HandleAsync(
            next,
            context,
            policy,
            authorizeResult);
    }
}