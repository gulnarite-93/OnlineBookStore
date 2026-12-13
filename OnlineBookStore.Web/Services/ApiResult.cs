using System.Net;

namespace OnlineBookStore.Web.Services;

public class ApiResult<T>
{
    public bool IsSuccess { get; private init; }
    public T? Data { get; private init; }
    public HttpStatusCode? StatusCode { get; private init; }
    public string? ErrorMessage { get; private init; }
    public Dictionary<string, string[]> ValidationErrors { get; private init; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;
    public bool IsUnauthorized => StatusCode == HttpStatusCode.Unauthorized;
    public bool IsServiceUnavailable { get; private init; }

    public static ApiResult<T> Success(T data) => new()
    {
        IsSuccess = true,
        Data = data,
        StatusCode = HttpStatusCode.OK
    };

    public static ApiResult<T> NotFound(string? errorMessage = null) => new()
    {
        IsSuccess = false,
        StatusCode = HttpStatusCode.NotFound,
        ErrorMessage = errorMessage ?? "Məlumat tapılmadı."
    };

    public static ApiResult<T> Failure(
        HttpStatusCode statusCode,
        string errorMessage,
        Dictionary<string, string[]>? validationErrors = null) => new()
    {
        IsSuccess = false,
        StatusCode = statusCode,
        ErrorMessage = errorMessage,
        ValidationErrors = validationErrors ?? new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    };

    public static ApiResult<T> Unavailable() => new()
    {
        IsSuccess = false,
        StatusCode = HttpStatusCode.ServiceUnavailable,
        IsServiceUnavailable = true,
        ErrorMessage = "Xidmət müvəqqəti əlçatmazdır."
    };
}

public class ApiResult
{
    public bool IsSuccess { get; private init; }
    public HttpStatusCode? StatusCode { get; private init; }
    public string? ErrorMessage { get; private init; }
    public Dictionary<string, string[]> ValidationErrors { get; private init; } = new(StringComparer.OrdinalIgnoreCase);

    public bool IsNotFound => StatusCode == HttpStatusCode.NotFound;
    public bool IsUnauthorized => StatusCode == HttpStatusCode.Unauthorized;
    public bool IsServiceUnavailable { get; private init; }

    public static ApiResult Success() => new()
    {
        IsSuccess = true,
        StatusCode = HttpStatusCode.NoContent
    };

    public static ApiResult Failure(
        HttpStatusCode statusCode,
        string errorMessage,
        Dictionary<string, string[]>? validationErrors = null) => new()
    {
        IsSuccess = false,
        StatusCode = statusCode,
        ErrorMessage = errorMessage,
        ValidationErrors = validationErrors ?? new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    };

    public static ApiResult Unavailable() => new()
    {
        IsSuccess = false,
        StatusCode = HttpStatusCode.ServiceUnavailable,
        IsServiceUnavailable = true,
        ErrorMessage = "Xidmət müvəqqəti əlçatmazdır."
    };
}
