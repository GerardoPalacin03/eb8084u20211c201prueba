using eb8084u20211c201prueba.API.Assets.Interfaces.Acl;
using eb8084u20211c201prueba.API.Operations.Application.CommandServices;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Errors;
using eb8084u20211c201prueba.API.Operations.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Application.Model;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Operations.Application.Internal.CommandServices;

/// <summary>Command service of the appointments.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class AppointmentCommandService(
    IAppointmentRepository appointmentRepository,
    IPatientRepository patientRepository,
    IAssetsContextFacade assetsContextFacade,
    IUnitOfWork unitOfWork)
    : IAppointmentCommandService
{
    /// <summary>Registers an appointment after checking the business rules.</summary>
    /// <param name="command">Patient and facility of the appointment.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The created appointment or the broken business rule.</returns>
    public async Task<Result<Appointment>> Handle(CreateAppointmentCommand command,
        CancellationToken cancellationToken)
    {
        var capacity = await assetsContextFacade.FetchFacilityCapacityById(command.FacilityId, cancellationToken);
        if (capacity == 0)
            return Result<Appointment>.Failure(OperationsErrors.FacilityNotFound);

        var patient = await patientRepository.FindByIdAsync(command.PatientId, cancellationToken);
        if (patient is null)
            return Result<Appointment>.Failure(OperationsErrors.PatientNotFound);

        if (await appointmentRepository.ExistsByPatientIdAsync(command.PatientId, cancellationToken))
            return Result<Appointment>.Failure(OperationsErrors.PatientAlreadyHasAppointment);

        if (await appointmentRepository.ExistsByInsurancePlanIdInAnotherFacilityAsync(
                patient.InsurancePlanId, command.FacilityId, cancellationToken))
            return Result<Appointment>.Failure(OperationsErrors.InsurancePlanAssignedToAnotherFacility);

        if (await appointmentRepository.CountByFacilityIdAsync(command.FacilityId, cancellationToken) >= capacity)
            return Result<Appointment>.Failure(OperationsErrors.FacilityCapacityExceeded);

        var appointment = new Appointment(command);
        await appointmentRepository.AddAsync(appointment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return Result<Appointment>.Success(appointment);
    }
}
