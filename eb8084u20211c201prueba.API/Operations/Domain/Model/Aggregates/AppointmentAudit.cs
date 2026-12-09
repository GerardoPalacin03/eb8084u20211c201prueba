using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;

/// <summary>Audit information of the Appointment aggregate.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public partial class Appointment : IEntityWithCreatedUpdatedDate
{
    public DateTimeOffset? CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // The package uses the names CreatedDate and UpdatedDate; they are redirected to the properties above
    DateTimeOffset? IEntityWithCreatedUpdatedDate.CreatedDate
    {
        get => CreatedAt;
        set => CreatedAt = value;
    }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.UpdatedDate
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }
}
