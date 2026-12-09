using Microsoft.AspNetCore.Mvc;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Shared.Application.Model;
using eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails;

namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts the outcomes of the operations context into HTTP responses.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class OperationsActionResultAssembler
{
    public static IActionResult ToActionResultFromCreateAppointmentResult(
        ControllerBase controller,
        Result<Appointment> result,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Appointment, IActionResult> successAction)
    {
        return result.IsSuccess
            ? successAction(result.Value!)
            : problemDetailsFactory.CreateProblemDetails(controller, result.Error!);
    }
}
