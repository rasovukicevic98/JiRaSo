using JiRaso.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace JiRaso.Api.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToActionResult<TValue>(
        this Result<TValue> result,
        Func<TValue, IActionResult>? onSuccess = null)
    {
        if (result.IsSuccess)
        {
            return onSuccess is not null
                ? onSuccess(result.Value)
                : new OkObjectResult(result.Value);
        }

        return ToProblemResult(result.Error);
    }

    public static IActionResult ToActionResult(
        this Result result,
        Func<IActionResult>? onSuccess = null)
    {
        if (result.IsSuccess)
        {
            return onSuccess is not null
                ? onSuccess()
                : new OkResult();
        }

        return ToProblemResult(result.Error);
    }

    private static IActionResult ToProblemResult(Error error)
    {
        var (statusCode, title) = error.Type switch
        {
            ErrorType.Validation => (StatusCodes.Status400BadRequest, "Validation Error"),
            ErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            ErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Forbidden"),
            ErrorType.NotFound => (StatusCodes.Status404NotFound, "Not Found"),
            ErrorType.Conflict => (StatusCodes.Status409Conflict, "Conflict"),
            _ => (StatusCodes.Status500InternalServerError, "Server Error")
        };

        ProblemDetails problemDetails = error.Type == ErrorType.Validation && error.ValidationErrors is not null
            ? new ValidationProblemDetails(
                error.ValidationErrors.ToDictionary(kvp => kvp.Key, kvp => kvp.Value))
            : new ProblemDetails();

        problemDetails.Status = statusCode;
        problemDetails.Title = title;
        problemDetails.Detail = error.Message;
        problemDetails.Extensions["code"] = error.Code;

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}
