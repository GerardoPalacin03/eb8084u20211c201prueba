using eb8084u20211c201prueba.API.Assets.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Resources;

namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts the request body into a command.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class CreateFacilityCommandFromResourceAssembler
{
    public static CreateFacilityCommand ToCommandFromResource(CreateFacilityResource resource)
    {
        // The [Required] attributes guarantee that the values are present
        return new CreateFacilityCommand(
            resource.MedicalUnitCode!,
            resource.FacilityType!,
            resource.CareClinicId!.Value,
            resource.Capacity!.Value);
    }
}
