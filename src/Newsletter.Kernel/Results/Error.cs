namespace Newsletter.Kernel.Results;

public sealed record Error(string Code, string Message, ErrorKind Kind)
{
    public static Error Failure(string code, string message) => new(code, message, ErrorKind.Failure);

    public static Error Validation(string code, string message) => new(code, message, ErrorKind.Validation);

    public static Error NotFound(string code, string message) => new(code, message, ErrorKind.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorKind.Conflict);

    public static Error Unavailable(string code, string message) => new(code, message, ErrorKind.Unavailable);

    public static Error NotFound<TEntity>(Guid id) =>
        NotFound($"{typeof(TEntity).Name}.NotFound", $"{typeof(TEntity).Name} '{id}' does not exist.");
}
