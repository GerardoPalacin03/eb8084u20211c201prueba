namespace eb8084u20211c201prueba.API.Assets.Interfaces.Acl;

/// <summary>What the assets context offers to other bounded contexts.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public interface IAssetsContextFacade
{
    /// <summary>Gets the capacity of a facility.</summary>
    /// <param name="facilityId">Facility identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The capacity, or 0 when the facility does not exist.</returns>
    Task<int> FetchFacilityCapacityById(int facilityId, CancellationToken cancellationToken);
}
