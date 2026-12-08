namespace OnlineBookStore.Business.Common;

public enum ServiceErrorType
{
    None = 0,
    BadRequest = 1,
    NotFound = 2,
    Unauthorized = 3,
    Forbidden = 4,
    Conflict = 5
}

public class ServiceResult
{
    public bool IsSuccess { get; protected init; }
    public ServiceErrorType ErrorType { get; protected init; }
    public string? ErrorMessage { get; protected init; }

    public static ServiceResult Success() => new()
    {
        IsSuccess = true,
        ErrorType = ServiceErrorType.None
    };

    public static ServiceResult BadRequest(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.BadRequest,
        ErrorMessage = errorMessage
    };

    public static ServiceResult NotFound(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.NotFound,
        ErrorMessage = errorMessage
    };

    public static ServiceResult Unauthorized(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Unauthorized,
        ErrorMessage = errorMessage
    };

    public static ServiceResult Forbidden(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Forbidden,
        ErrorMessage = errorMessage
    };

    public static ServiceResult Conflict(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Conflict,
        ErrorMessage = errorMessage
    };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; private init; }

    public static ServiceResult<T> Success(T data) => new()
    {
        IsSuccess = true,
        Data = data,
        ErrorType = ServiceErrorType.None
    };

    public new static ServiceResult<T> BadRequest(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.BadRequest,
        ErrorMessage = errorMessage
    };

    public static ServiceResult<T> BadRequest(string errorMessage, T data) => new()
    {
        IsSuccess = false,
        Data = data,
        ErrorType = ServiceErrorType.BadRequest,
        ErrorMessage = errorMessage
    };

    public new static ServiceResult<T> NotFound(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.NotFound,
        ErrorMessage = errorMessage
    };

    public new static ServiceResult<T> Unauthorized(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Unauthorized,
        ErrorMessage = errorMessage
    };

    public new static ServiceResult<T> Forbidden(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Forbidden,
        ErrorMessage = errorMessage
    };

    public new static ServiceResult<T> Conflict(string errorMessage) => new()
    {
        IsSuccess = false,
        ErrorType = ServiceErrorType.Conflict,
        ErrorMessage = errorMessage
    };
}
