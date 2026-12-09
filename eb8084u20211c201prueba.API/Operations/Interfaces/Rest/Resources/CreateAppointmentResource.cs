using System.ComponentModel.DataAnnotations;

namespace eb8084u20211c201prueba.API.Operations.Interfaces.Rest.Resources;

/// <summary>Request body to register an appointment. The facility comes in the URL.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public record CreateAppointmentResource([Required] int? PatientId);
