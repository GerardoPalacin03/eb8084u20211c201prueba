using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using eb8084u20211c201prueba.API.Shared.Resources;
using eb8084u20211c201prueba.API.Shared.Resources.Errors;

namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Pipeline.Middleware.Components;

/// <summary>Turns unexpected exceptions into a localized problem details response.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger,
    IProblemDetailsService problemDetailsService,
    IStringLocalizer<CommonMessages> commonLocalizer,
    IStringLocalizer<ErrorMessages> errorLocalizer)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "An unhandled exception occurred");
        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = commonLocalizer["InternalServerError"],
                Detail = errorLocalizer["GenericError"],
                Instance = httpContext.Request.Path
            }
        });
    }
}
