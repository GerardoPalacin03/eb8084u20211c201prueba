namespace eb8084u20211c201prueba.API.Operations.Domain.Model.Commands;

/// <summary>Command to register an appointment in a facility.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CreateAppointmentCommand(int PatientId, int FacilityId);
