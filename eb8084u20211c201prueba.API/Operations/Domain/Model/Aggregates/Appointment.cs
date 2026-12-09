using eb8084u20211c201prueba.API.Operations.Domain.Model.Commands;

namespace eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;

/// <summary>Medical appointment aggregate root.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public partial class Appointment
{
    // Required by Entity Framework Core
    private Appointment()
    {
    }

    /// <summary>Creates an appointment scheduled at the current date and time.</summary>
    /// <param name="command">Patient and facility of the appointment.</param>
    public Appointment(CreateAppointmentCommand command)
    {
        PatientId = command.PatientId;
        FacilityId = command.FacilityId;
        ScheduledAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public int PatientId { get; private set; }
    public int FacilityId { get; private set; }
    public DateTime ScheduledAt { get; private set; }
}
