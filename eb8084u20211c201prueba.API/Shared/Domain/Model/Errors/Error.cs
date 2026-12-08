namespace eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;

/// <summary>Kind of error. It decides the HTTP status code of the response.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public enum EErrorType
{
    Validation,
    NotFound,
    Conflict
}

/// <summary>Business error. The code is also the localization resource key.</summary>
/// <remarks>Gerardo Palacin</remarks>
public record Error(string Code, string Message, EErrorType Type)
{
    public static Error Validation(string code, string message) => new(code, message, EErrorType.Validation);
    public static Error NotFound(string code, string message) => new(code, message, EErrorType.NotFound);
    public static Error Conflict(string code, string message) => new(code, message, EErrorType.Conflict);
}
