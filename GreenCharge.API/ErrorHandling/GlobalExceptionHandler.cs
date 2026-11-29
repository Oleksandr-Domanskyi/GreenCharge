using GreenCharge.API.Extensions;
using GreenCharge.Application.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace GreenCharge.API.ErrorHandling;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var error = exception switch
        {
            BadHttpRequestException badRequest => Error.Validation("Request.Invalid", badRequest.Message),
            _ => Error.Unexpected("Something went wrong. Please try again later."),
        };

        if (error.Type == ErrorType.Unexpected)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        var result = Result.Fail(error);
        await result.ToHttpResult().ExecuteAsync(httpContext);

        return true;
    }
}
