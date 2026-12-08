using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;
using eb8084u20211c201prueba.API.Assets.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace eb8084u20211c201prueba.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework Core repository of the facilities.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class FacilityRepository(AppDbContext context) : BaseRepository<Facility>(context), IFacilityRepository
{
    public async Task<bool> ExistsByMedicalUnitCodeAsync(MedicalUnitCode medicalUnitCode,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Facility>()
            .AnyAsync(facility => facility.MedicalUnitCode == medicalUnitCode, cancellationToken);
    }
}
