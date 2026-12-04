using BazarPlatform.Application.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace BazarPlatfrom.Api.Middlewares;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var response = ApiResponse<object>.Failure("حدث خطأ غير متوقع في السيرفر، يرجى المحاولة لاحقاً.");

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
        return true;
    }
}