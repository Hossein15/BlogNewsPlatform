namespace Framework.Application.Contracts;

public sealed class OperationResult
{
    private OperationResult(bool succeeded, IReadOnlyCollection<string> errors)
    {
        Succeeded = succeeded;
        Errors = errors;
    }

    public bool Succeeded { get; }
    public IReadOnlyCollection<string> Errors { get; }

    public static OperationResult Success() => new(true, []);
    public static OperationResult Failure(params string[] errors) =>
        new(false, errors.Length == 0 ? ["The operation failed."] : errors);
}

public sealed class OperationResult<T>
{
    private OperationResult(bool succeeded, T? value, IReadOnlyCollection<string> errors)
    {
        Succeeded = succeeded;
        Value = value;
        Errors = errors;
    }

    public bool Succeeded { get; }
    public T? Value { get; }
    public IReadOnlyCollection<string> Errors { get; }

    public static OperationResult<T> Success(T value) => new(true, value, []);
    public static OperationResult<T> Failure(params string[] errors) =>
        new(false, default, errors.Length == 0 ? ["The operation failed."] : errors);
}
