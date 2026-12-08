using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Assets.Domain.Repositories;

/// <summary>Persistence contract of the facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IFacilityRepository : IBaseRepository<Facility>
{
    Task<bool> ExistsByMedicalUnitCodeAsync(MedicalUnitCode medicalUnitCode, CancellationToken cancellationToken);
}
