using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Operations.Domain.Repositories;

/// <summary>Persistence contract of the appointments.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public interface IAppointmentRepository : IBaseRepository<Appointment>
{
    Task<bool> ExistsByPatientIdAsync(int patientId, CancellationToken cancellationToken);

    Task<bool> ExistsByInsurancePlanIdInAnotherFacilityAsync(int insurancePlanId, int facilityId,
        CancellationToken cancellationToken);

    Task<int> CountByFacilityIdAsync(int facilityId, CancellationToken cancellationToken);
}
