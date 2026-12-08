using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using eb8084u20211c201prueba.API.Shared.Resources;
using eb8084u20211c201prueba.API.Shared.Resources.Errors;

namespace eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>Answers requests with missing fields or an unreadable body.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class InvalidRequestResponseFactory
{
    public static IActionResult Create(ActionContext context)
    {
        var services = context.HttpContext.RequestServices;
        var commonLocalizer = services.GetRequiredService<IStringLocalizer<CommonMessages>>();
        var errorLocalizer = services.GetRequiredService<IStringLocalizer<ErrorMessages>>();

        return new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = commonLocalizer["Validation"],
            Detail = errorLocalizer["Request.InvalidBody"],
            Instance = context.HttpContext.Request.Path
        });
    }
}
