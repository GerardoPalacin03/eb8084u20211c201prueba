using eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;

namespace eb8084u20211c201prueba.API.Operations.Domain.Model.Errors;

/// <summary>Business errors of the operations context.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class OperationsErrors
{
    public static readonly Error FacilityNotFound =
        Error.NotFound("Operations.FacilityNotFound", "The facility was not found.");

    public static readonly Error PatientNotFound =
        Error.NotFound("Operations.PatientNotFound", "The patient was not found.");

    public static readonly Error PatientAlreadyHasAppointment =
        Error.Conflict("Operations.PatientAlreadyHasAppointment", "The patient already has an appointment.");

    public static readonly Error InsurancePlanAssignedToAnotherFacility =
        Error.Conflict("Operations.InsurancePlanAssignedToAnotherFacility",
            "Patients of this insurance plan are assigned to another facility.");

    public static readonly Error FacilityCapacityExceeded =
        Error.Conflict("Operations.FacilityCapacityExceeded", "The facility has reached its capacity.");
}
