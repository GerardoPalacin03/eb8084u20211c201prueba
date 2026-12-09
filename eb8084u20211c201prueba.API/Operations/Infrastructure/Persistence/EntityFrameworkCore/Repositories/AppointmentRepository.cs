using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;
using eb8084u20211c201prueba.API.Operations.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework Core repository of the appointments.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class AppointmentRepository(AppDbContext context)
    : BaseRepository<Appointment>(context), IAppointmentRepository
{
    public async Task<bool> ExistsByPatientIdAsync(int patientId, CancellationToken cancellationToken)
    {
        return await Context.Set<Appointment>()
            .AnyAsync(appointment => appointment.PatientId == patientId, cancellationToken);
    }

    public async Task<bool> ExistsByInsurancePlanIdInAnotherFacilityAsync(int insurancePlanId, int facilityId,
        CancellationToken cancellationToken)
    {
        return await Context.Set<Appointment>()
            .AnyAsync(appointment => appointment.FacilityId != facilityId
                                     && Context.Set<Patient>().Any(patient =>
                                         patient.Id == appointment.PatientId
                                         && patient.InsurancePlanId == insurancePlanId),
                cancellationToken);
    }

    public async Task<int> CountByFacilityIdAsync(int facilityId, CancellationToken cancellationToken)
    {
        return await Context.Set<Appointment>()
            .CountAsync(appointment => appointment.FacilityId == facilityId, cancellationToken);
    }
}
