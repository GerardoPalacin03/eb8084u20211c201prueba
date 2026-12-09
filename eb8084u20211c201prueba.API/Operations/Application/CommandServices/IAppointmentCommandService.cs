using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Commands;
using eb8084u20211c201prueba.API.Shared.Application.Model;

namespace eb8084u20211c201prueba.API.Operations.Application.CommandServices;

/// <summary>Handles the commands of the appointments.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public interface IAppointmentCommandService
{
    Task<Result<Appointment>> Handle(CreateAppointmentCommand command, CancellationToken cancellationToken);
}
