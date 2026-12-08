using eb8084u20211c201prueba.API.Shared.Domain.Model.Errors;

namespace eb8084u20211c201prueba.API.Shared.Application.Model;

/// <summary>Outcome of a command: a value on success or an error on failure.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class Result<T>
{
    private Result(T? value, Error? error)
    {
        Value = value;
        Error = error;
    }

    public T? Value { get; }
    public Error? Error { get; }
    public bool IsSuccess => Error is null;

    public static Result<T> Success(T value) => new(value, null);
    public static Result<T> Failure(Error error) => new(default, error);
}
