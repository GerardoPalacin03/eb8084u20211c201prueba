using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using eb8084u20211c201prueba.API.Operations.Application.CommandServices;
using eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Resources;
using eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Transform;
using ProblemDetailsFactory = eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails.ProblemDetailsFactory;

namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest;

/// <summary>REST endpoint of the appointments of a facility.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
[ApiController]
[Route("api/v1/facilities/{facilityId:int}/appointments")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Facilities")]
public class FacilityAppointmentsController(
    IAppointmentCommandService appointmentCommandService,
    ProblemDetailsFactory problemDetailsFactory)
    : ControllerBase
{
    /// <summary>Registers an appointment in a facility.</summary>
    /// <param name="facilityId">Facility identifier.</param>
    /// <param name="resource">Patient of the appointment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>201 with the created appointment, 400, 404 or 409.</returns>
    [HttpPost]
    [EndpointSummary("Create an appointment")]
    [EndpointDescription("Registers a medical appointment of a patient in a facility.")]
    [ProducesResponseType(typeof(AppointmentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAppointment(
        [FromRoute] int facilityId,
        [FromBody] CreateAppointmentResource resource,
        CancellationToken cancellationToken)
    {
        var createAppointmentCommand =
            CreateAppointmentCommandFromResourceAssembler.ToCommandFromResource(resource, facilityId);
        var result = await appointmentCommandService.Handle(createAppointmentCommand, cancellationToken);
        return OperationsActionResultAssembler.ToActionResultFromCreateAppointmentResult(
            this,
            result,
            problemDetailsFactory,
            appointment => StatusCode(StatusCodes.Status201Created,
                AppointmentResourceFromEntityAssembler.ToResourceFromEntity(appointment)));
    }
}
