using eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;

namespace eb8084u20211c201prueba.API.Assets.Domain.Model.Errors;

/// <summary>Business errors of the assets context.</summary>
/// <remarks>Gerardo Palacin</remarks>
public static class AssetsErrors
{
    public static readonly Error DuplicateMedicalUnitCode =
        Error.Conflict("Assets.DuplicateMedicalUnitCode", "A facility with the same medical unit code already exists.");

    public static readonly Error FacilityNotFound =
        Error.NotFound("Assets.FacilityNotFound", "The facility was not found.");
}
