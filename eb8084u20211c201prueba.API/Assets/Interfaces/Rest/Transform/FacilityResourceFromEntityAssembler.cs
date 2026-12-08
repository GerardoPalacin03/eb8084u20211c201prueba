using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Resources;

namespace eb8084u20211c201prueba.API.Assets.Interfaces.Rest.Transform;

/// <summary>Converts a facility into its response resource.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class FacilityResourceFromEntityAssembler
{
    public static FacilityResource ToResourceFromEntity(Facility entity)
    {
        return new FacilityResource(
            entity.Id,
            entity.MedicalUnitCode.Value,
            entity.FacilityType.ToString(),
            entity.CareClinicId.Value,
            entity.Capacity.Value);
    }
}
