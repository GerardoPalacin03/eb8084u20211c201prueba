using eb8084u20211c201prueba.API.Operations.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Resources;

namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts the request into a command.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class CreateAppointmentCommandFromResourceAssembler
{
    public static CreateAppointmentCommand ToCommandFromResource(CreateAppointmentResource resource, int facilityId)
    {
        return new CreateAppointmentCommand(resource.PatientId!.Value, facilityId);
    }
}
