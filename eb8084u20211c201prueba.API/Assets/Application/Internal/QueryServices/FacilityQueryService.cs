using eb8084u20211c201prueba.API.Assets.Application.QueryServices;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Queries;
using eb8084u20211c201prueba.API.Assets.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Assets.Application.Internal.QueryServices;

/// <summary>Query service of the facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class FacilityQueryService(IFacilityRepository facilityRepository) : IFacilityQueryService
{
    public async Task<Facility?> Handle(GetFacilityByIdQuery query, CancellationToken cancellationToken)
    {
        return await facilityRepository.FindByIdAsNoTrackingAsync(query.FacilityId, cancellationToken);
    }
}
