using System.Text.RegularExpressions;
using eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;

namespace eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;

/// <summary>Medical unit code: three uppercase letters, a hyphen and four digits (MED-4321).</summary>
/// <remarks>Gerardo Palacin</remarks>
public partial record MedicalUnitCode
{
    public MedicalUnitCode(string value)
    {
        if (!Format().IsMatch(value))
            throw new DomainValidationException("Assets.InvalidMedicalUnitCode",
                "The medical unit code must have the format AAA-0000.");
        Value = value;
    }

    public string Value { get; }

    [GeneratedRegex(@"\A[A-Z]{3}-[0-9]{4}\z")]
    private static partial Regex Format();
}
