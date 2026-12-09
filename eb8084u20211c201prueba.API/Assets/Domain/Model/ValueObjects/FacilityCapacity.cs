using eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;

namespace eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;

/// <summary>Maximum number of appointments of a facility, between 20 and 40.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record FacilityCapacity
{
    public FacilityCapacity(int value)
    {
        if (value is < 20 or > 40)
            throw new DomainValidationException("Assets.InvalidCapacity", "The capacity must be between 20 and 40.");
        Value = value;
    }

    public int Value { get; }
}
