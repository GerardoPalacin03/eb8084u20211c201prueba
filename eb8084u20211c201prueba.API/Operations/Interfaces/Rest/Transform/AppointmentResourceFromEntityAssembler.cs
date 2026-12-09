using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Resources;

namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Transform;

/// <summary>Converts an appointment into its response resource.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class AppointmentResourceFromEntityAssembler
{
    public static AppointmentResource ToResourceFromEntity(Appointment entity)
    {
        return new AppointmentResource(entity.Id, entity.PatientId, entity.FacilityId, entity.ScheduledAt);
    }
}
