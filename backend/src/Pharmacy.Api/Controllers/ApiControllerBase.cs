using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Errors;
using Pharmacy.Application.Common.Results;

namespace Pharmacy.Api.Controllers;

/// <summary>
/// Shared by every controller: turns an application <see cref="Result"/> into an HTTP response the
/// same way everywhere. Success returns the value; failure returns a problem response whose status
/// comes from the error type.
/// </summary>
[ApiController]
[Authorize]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult FromResult<T>(Result<T> result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (result.IsSuccess)
        {
            return StatusCode(successStatusCode, result.Value);
        }

        return ProblemResponse(result.Error!);
    }

    protected IActionResult ProblemResponse(Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        if (error.Type == ErrorType.Validation)
        {
            var validationProblem = new ValidationProblemDetails(
                (error.ValidationErrors ?? new Dictionary<string, string[]>())
                    .ToDictionary(x => x.Key, x => x.Value))
            {
                Status = status,
                Title = error.Message,
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1"
            };

            validationProblem.Extensions["code"] = error.Code;

            return ValidationProblem(validationProblem);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = error.Message,
            Type = $"https://tools.ietf.org/html/rfc9110#section-15.{(status / 100 == 4 ? "5" : "6")}.{status % 100}",
            Instance = HttpContext.Request.Path
        };

        problem.Extensions["code"] = error.Code;

        return StatusCode(status, problem);
    }
}
