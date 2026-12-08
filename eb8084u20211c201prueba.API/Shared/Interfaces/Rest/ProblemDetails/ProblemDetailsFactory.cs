using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;
using eb8084u20211c201prueba.API.Shared.Resources;
using eb8084u20211c201prueba.API.Shared.Resources.Errors;

namespace eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>Builds localized problem details responses from business errors.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class ProblemDetailsFactory(
    IStringLocalizer<CommonMessages> commonLocalizer,
    IStringLocalizer<ErrorMessages> errorLocalizer)
{
    /// <summary>Creates the error response.</summary>
    /// <param name="controller">Controller that answers the request.</param>
    /// <param name="error">Business error.</param>
    /// <returns>A response with the status code that matches the error type.</returns>
    public IActionResult CreateProblemDetails(ControllerBase controller, Error error)
    {
        var statusCode = error.Type switch
        {
            EErrorType.NotFound => StatusCodes.Status404NotFound,
            EErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest
        };

        return controller.StatusCode(statusCode, new Microsoft.AspNetCore.Mvc.ProblemDetails
        {
            Status = statusCode,
            Title = commonLocalizer[error.Type.ToString()],
            Detail = errorLocalizer[error.Code],
            Instance = controller.HttpContext.Request.Path
        });
    }
}
