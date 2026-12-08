namespace eb8084u20211c201prueba.API.Shared.Domain.Model.Exceptions;

/// <summary>Thrown when a value breaks a domain rule.</summary>
/// <remarks>Gerardo Palacin</remarks>
/// <param name="code">Localization resource key.</param>
/// <param name="message">English description of the broken rule.</param>
public class DomainValidationException(string code, string message) : ArgumentException(message)
{
    public string Code { get; } = code;
}
