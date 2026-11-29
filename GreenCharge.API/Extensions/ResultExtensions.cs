using GreenCharge.Application.Common;

namespace GreenCharge.API.Extensions;

public static class ResultExtensions
{
    public static IResult ToHttpResult(this Result result, int successStatusCode = StatusCodes.Status200OK)
    {
        var statusCode = result.Success ? successStatusCode : ToStatusCode(result.Errors[0].Type);

        // Serialized as object so the JSON includes "data" when the result is a Result<T>.
        return Results.Json<object>(result, statusCode: statusCode);
    }

    private static int ToStatusCode(ErrorType errorType) => errorType switch
    {
        ErrorType.Validation => StatusCodes.Status400BadRequest,
        ErrorType.NotFound => StatusCodes.Status404NotFound,
        ErrorType.Conflict => StatusCodes.Status409Conflict,
        ErrorType.Unavailable => StatusCodes.Status503ServiceUnavailable,
        _ => StatusCodes.Status500InternalServerError,
    };
}
