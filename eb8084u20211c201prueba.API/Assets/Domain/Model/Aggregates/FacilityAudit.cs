using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;

/// <summary>Audit information of the Facility aggregate.</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial class Facility : IEntityWithCreatedUpdatedDate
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
