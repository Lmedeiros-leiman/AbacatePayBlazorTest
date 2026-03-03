namespace GatosPagosBlazor.Models.ValueObjects;


public abstract record Result<T>
{
    public IReadOnlyList<Warning> Warnings { get; init; } = [];

    public sealed record Success(T Value) : Result<T>;
    public static Result<T> Ok(T value) => new Success(value);

    public sealed record Failure(Error Error, string? StackTrace = null) 
        : Result<T>;
}

public record Warning(string Code, string Message);
public record Error(string Code, string Message);