using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Shared.Application.Model;

namespace eb8084u20211c201prueba.API.Assets.Application.CommandServices;

/// <summary>Handles the commands of the facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IFacilityCommandService
{
    Task<Result<Facility>> Handle(CreateFacilityCommand command, CancellationToken cancellationToken);
}
