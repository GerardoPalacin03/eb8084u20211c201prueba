using eb8084u20211c201prueba.API.Shared.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework Core implementation of the unit of work.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public async Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
