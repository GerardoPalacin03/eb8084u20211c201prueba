using System.ComponentModel.DataAnnotations;

namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Resources;

/// <summary>Request body to register a facility. All the fields are required.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CreateFacilityResource(
    [Required] string? MedicalUnitCode,
    [Required] string? FacilityType,
    [Required] int? CareClinicId,
    [Required] int? Capacity);
