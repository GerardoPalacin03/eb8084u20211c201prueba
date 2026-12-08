using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Queries;

namespace eb8084u20211c201prueba.API.Assets.Application.QueryServices;

/// <summary>Handles the queries of the facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IFacilityQueryService
{
    Task<Facility?> Handle(GetFacilityByIdQuery query, CancellationToken cancellationToken);
}
