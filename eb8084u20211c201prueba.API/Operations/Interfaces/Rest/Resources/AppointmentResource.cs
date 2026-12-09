namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Resources;

/// <summary>Appointment data of the responses, without audit attributes.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public record AppointmentResource(int Id, int PatientId, int FacilityId, DateTime ScheduledAt);
