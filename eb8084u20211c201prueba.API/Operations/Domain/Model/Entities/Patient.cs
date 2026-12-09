using eb8084u20211c201prueba.API.Shared.Domain.Model.ValueObjects;

namespace eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;

/// <summary>Patient entity. Its data is predefined and registered by seeding.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class Patient
{
    // Required by Entity Framework Core
    private Patient()
    {
    }

    /// <summary>Creates a patient with a known id.</summary>
    public Patient(int id, string firstName, string lastName, int careClinicId, int insurancePlanId)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        CareClinicId = new CareClinicId(careClinicId);
        InsurancePlanId = insurancePlanId;
    }

    public int Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public CareClinicId CareClinicId { get; private set; } = null!;
    public int InsurancePlanId { get; private set; }
}
