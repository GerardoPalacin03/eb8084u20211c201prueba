namespace eb8084u20211c201prueba.API.Shared.Domain.Repositories;

/// <summary>Confirms the pending changes as a single transaction.</summary>
/// <remarks>Gerardo Palacin</remarks>
public interface IUnitOfWork
{
    Task CompleteAsync(CancellationToken cancellationToken = default);
}
