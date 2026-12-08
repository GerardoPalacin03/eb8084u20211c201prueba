using eb8084u20211c201prueba.API.Assets.Application.CommandServices;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Errors;
using eb8084u20211c201prueba.API.Assets.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Application.Model;
using eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;
using eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Assets.Application.Internal.CommandServices;

/// <summary>Command service of the facilities.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class FacilityCommandService(IFacilityRepository facilityRepository, IUnitOfWork unitOfWork)
    : IFacilityCommandService
{
    /// <summary>Registers a facility.</summary>
    /// <param name="command">Data of the new facility.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created facility or the broken business rule.</returns>
    public async Task<Result<Facility>> Handle(CreateFacilityCommand command, CancellationToken cancellationToken)
    {
        Facility facility;
        try
        {
            facility = new Facility(command);
        }
        catch (DomainValidationException exception)
        {
            return Result<Facility>.Failure(Error.Validation(exception.Code, exception.Message));
        }

        if (await facilityRepository.ExistsByMedicalUnitCodeAsync(facility.MedicalUnitCode, cancellationToken))
            return Result<Facility>.Failure(AssetsErrors.DuplicateMedicalUnitCode);

        await facilityRepository.AddAsync(facility, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Facility>.Success(facility);
    }
}
