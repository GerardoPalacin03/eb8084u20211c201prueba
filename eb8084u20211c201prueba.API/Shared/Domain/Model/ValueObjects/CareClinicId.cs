using eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;

namespace eb8084u20211c201prueba.API.Shared.Domain.Model.ValueObjects;

/// <summary>Care clinic identifier. The only valid values are 1, 2 and 3.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record CareClinicId
{
    public CareClinicId(int value)
    {
        if (value is < 1 or > 3)
            throw new DomainValidationException("Shared.InvalidCareClinicId", "The care clinic id must be 1, 2 or 3.");
        Value = value;
    }

    public int Value { get; }
}
