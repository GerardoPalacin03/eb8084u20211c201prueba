using eb8084u20211c201prueba.API.Assets.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;
using eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;
using eb8084u20211c201prueba.API.Shared.Domain.Model.ValueObjects;

namespace eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;

/// <summary>Medical facility aggregate root.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial class Facility
{
    // Required by Entity Framework Core
    private Facility()
    {
    }

    /// <summary>Creates a facility, validating its business rules.</summary>
    /// <param name="command">Data of the new facility.</param>
    public Facility(CreateFacilityCommand command)
    {
        MedicalUnitCode = new MedicalUnitCode(command.MedicalUnitCode);
        FacilityType = ParseFacilityType(command.FacilityType);
        CareClinicId = new CareClinicId(command.CareClinicId);
        Capacity = new FacilityCapacity(command.Capacity);
    }

    public int Id { get; private set; }
    public MedicalUnitCode MedicalUnitCode { get; private set; } = null!;
    public EFacilityType FacilityType { get; private set; }
    public CareClinicId CareClinicId { get; private set; } = null!;
    public FacilityCapacity Capacity { get; private set; } = null!;

    // Enum.TryParse is avoided because it also accepts numbers such as "0"
    private static EFacilityType ParseFacilityType(string value) => value switch
    {
        "A" => EFacilityType.A,
        "B" => EFacilityType.B,
        "C" => EFacilityType.C,
        "D" => EFacilityType.D,
        _ => throw new DomainValidationException("Assets.InvalidFacilityType", "The facility type must be A, B, C or D.")
    };
}
