using Microsoft.AspNetCore.Mvc;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Errors;
using eb8084u20211c201prueba.API.Shared.Application.Model;
using eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails;

namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts the outcomes of the assets context into HTTP responses.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class AssetsActionResultAssembler
{
    public static IActionResult ToActionResultFromCreateFacilityResult(
        ControllerBase controller,
        Result<Facility> result,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Facility, IActionResult> successAction)
    {
        return result.IsSuccess
            ? successAction(result.Value!)
            : problemDetailsFactory.CreateProblemDetails(controller, result.Error!);
    }

    public static IActionResult ToActionResultFromGetFacilityByIdResult(
        ControllerBase controller,
        Facility? facility,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Facility, IActionResult> successAction)
    {
        return facility is null
            ? problemDetailsFactory.CreateProblemDetails(controller, AssetsErrors.FacilityNotFound)
            : successAction(facility);
    }
}
