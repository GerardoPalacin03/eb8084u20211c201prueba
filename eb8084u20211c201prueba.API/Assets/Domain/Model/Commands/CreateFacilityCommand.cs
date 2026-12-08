namespace eb8084u20211c201prueba.API.Assets.Domain.Model.Commands;

/// <summary>Command to register a medical facility.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CreateFacilityCommand(string MedicalUnitCode, string FacilityType, int CareClinicId, int Capacity);
