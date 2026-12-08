using eb8084u20211c201prueba.API.Assets.Application.QueryServices;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Queries;
using eb8084u20211c201prueba.API.Assets.Interfaces.Acl;

namespace eb8084u20211c201prueba.API.Assets.Application.Acl;

/// <summary>Anti-corruption layer of the assets context.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class AssetsContextFacade(IFacilityQueryService facilityQueryService) : IAssetsContextFacade
{
    public async Task<int> FetchFacilityCapacityById(int facilityId, CancellationToken cancellationToken)
    {
        var getFacilityByIdQuery = new GetFacilityByIdQuery(facilityId);
        var facility = await facilityQueryService.Handle(getFacilityByIdQuery, cancellationToken);
        return facility?.Capacity.Value ?? 0;
    }
}
