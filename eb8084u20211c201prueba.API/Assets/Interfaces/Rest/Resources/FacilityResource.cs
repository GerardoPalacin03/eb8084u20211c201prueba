namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Resources;

/// <summary>Facility data of the responses, without audit attributes.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record FacilityResource(int Id, string MedicalUnitCode, string FacilityType, int CareClinicId, int Capacity);
