namespace TradeVibe.API.Dtos.Common;

public enum ResultStatus { Ok, NotFound, Conflict, ValidationError }

public sealed class Result<T>
{
    public ResultStatus Status { get; init; }
    public T? Value { get; init; }
    public string? Error { get; init; }

    public bool IsSuccess => Status == ResultStatus.Ok;

    public static Result<T> Ok(T value) => new() { Status = ResultStatus.Ok, Value = value };
    public static Result<T> NotFound(string? error = null) => new() { Status = ResultStatus.NotFound, Error = error };
    public static Result<T> Conflict(string error) => new() { Status = ResultStatus.Conflict, Error = error };
    public static Result<T> Validation(string error) => new() { Status = ResultStatus.ValidationError, Error = error };
}