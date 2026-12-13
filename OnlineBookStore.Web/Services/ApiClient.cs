using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using OnlineBookStore.Web.ViewModels;
using OnlineBookStore.Web.ViewModels.Auth;
using OnlineBookStore.Web.ViewModels.Cart;
using OnlineBookStore.Web.ViewModels.Orders;

namespace OnlineBookStore.Web.Services;

public static class WebClaimTypes
{
    public const string AccessToken = "access_token";
}

public class ApiClient : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task<ApiResult<PagedResultViewModel<BookViewModel>>> GetBooksAsync(
        BookFilterViewModel filter,
        CancellationToken cancellationToken = default)
    {
        var query = new Dictionary<string, string?>
        {
            ["page"] = filter.Page.ToString(CultureInfo.InvariantCulture),
            ["pageSize"] = filter.PageSize.ToString(CultureInfo.InvariantCulture)
        };

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query["search"] = filter.Search.Trim();
        }

        if (filter.CategoryId.HasValue)
        {
            query["categoryId"] = filter.CategoryId.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (filter.AuthorId.HasValue)
        {
            query["authorId"] = filter.AuthorId.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (filter.MinPrice.HasValue)
        {
            query["minPrice"] = filter.MinPrice.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (filter.MaxPrice.HasValue)
        {
            query["maxPrice"] = filter.MaxPrice.Value.ToString(CultureInfo.InvariantCulture);
        }

        if (filter.InStockOnly)
        {
            query["inStockOnly"] = "true";
        }

        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            query["sortBy"] = filter.SortBy.Trim();
        }

        if (!string.IsNullOrWhiteSpace(filter.SortDirection))
        {
            query["sortDirection"] = filter.SortDirection.Trim();
        }

        var url = QueryHelpers.AddQueryString("/api/books", query);
        return await SendAsync<PagedResultViewModel<BookViewModel>>(HttpMethod.Get, url, null, cancellationToken);
    }

    public Task<ApiResult<BookViewModel>> GetBookByIdAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync<BookViewModel>(HttpMethod.Get, $"/api/books/{id}", null, cancellationToken);

    public Task<ApiResult<List<CategoryViewModel>>> GetCategoriesAsync(CancellationToken cancellationToken = default) =>
        SendAsync<List<CategoryViewModel>>(HttpMethod.Get, "/api/categories", null, cancellationToken);

    public Task<ApiResult<AuthResponseViewModel>> LoginAsync(LoginViewModel model, CancellationToken cancellationToken = default) =>
        SendAsync<AuthResponseViewModel>(
            HttpMethod.Post,
            "/api/auth/login",
            new { email = model.Email, password = model.Password },
            cancellationToken);

    public Task<ApiResult<AuthResponseViewModel>> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default) =>
        SendAsync<AuthResponseViewModel>(
            HttpMethod.Post,
            "/api/auth/register",
            new { fullName = model.FullName, email = model.Email, password = model.Password },
            cancellationToken);

    public Task<ApiResult<CartViewModel>> GetCartAsync(CancellationToken cancellationToken = default) =>
        SendAsync<CartViewModel>(HttpMethod.Get, "/api/cart", null, cancellationToken);

    public Task<ApiResult<CartViewModel>> AddToCartAsync(int bookId, int quantity, CancellationToken cancellationToken = default) =>
        SendAsync<CartViewModel>(
            HttpMethod.Post,
            "/api/cart/items",
            new { bookId, quantity },
            cancellationToken);

    public Task<ApiResult<CartViewModel>> UpdateCartItemAsync(int bookId, int quantity, CancellationToken cancellationToken = default) =>
        SendAsync<CartViewModel>(
            HttpMethod.Put,
            $"/api/cart/items/{bookId}",
            new { quantity },
            cancellationToken);

    public Task<ApiResult> RemoveCartItemAsync(int bookId, CancellationToken cancellationToken = default) =>
        SendNoContentAsync(HttpMethod.Delete, $"/api/cart/items/{bookId}", cancellationToken);

    public Task<ApiResult> ClearCartAsync(CancellationToken cancellationToken = default) =>
        SendNoContentAsync(HttpMethod.Delete, "/api/cart", cancellationToken);

    public Task<ApiResult<OrderViewModel>> CreateOrderAsync(string shippingAddress, CancellationToken cancellationToken = default) =>
        SendAsync<OrderViewModel>(
            HttpMethod.Post,
            "/api/orders",
            new { shippingAddress = shippingAddress ?? string.Empty },
            cancellationToken);

    public Task<ApiResult<List<OrderViewModel>>> GetMyOrdersAsync(CancellationToken cancellationToken = default) =>
        SendAsync<List<OrderViewModel>>(HttpMethod.Get, "/api/orders", null, cancellationToken);

    public Task<ApiResult<OrderViewModel>> GetMyOrderByIdAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync<OrderViewModel>(HttpMethod.Get, $"/api/orders/{id}", null, cancellationToken);

    public Task<ApiResult<OrderViewModel>> CancelOrderAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync<OrderViewModel>(HttpMethod.Post, $"/api/orders/{id}/cancel", null, cancellationToken);

    public Task<ApiResult<PaymentResultViewModel>> PayOrderAsync(int id, PayViewModel model, CancellationToken cancellationToken = default) =>
        SendAsync<PaymentResultViewModel>(
            HttpMethod.Post,
            $"/api/orders/{id}/pay",
            new
            {
                cardNumber = model.CardNumber ?? string.Empty,
                cardHolderName = model.CardHolderName ?? string.Empty,
                expiryMonth = model.ExpiryMonth ?? 0,
                expiryYear = model.ExpiryYear ?? 0,
                cvv = model.Cvv ?? string.Empty
            },
            cancellationToken);

    public Task<ApiResult<List<PaymentResultViewModel>>> GetOrderPaymentsAsync(int id, CancellationToken cancellationToken = default) =>
        SendAsync<List<PaymentResultViewModel>>(HttpMethod.Get, $"/api/orders/{id}/payments", null, cancellationToken);

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        object? payload,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = CreateRequest(method, url, payload);
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
                if (data is null)
                {
                    return ApiResult<T>.Failure(HttpStatusCode.InternalServerError, "Xidmət cavabı oxunarkən xəta baş verdi.");
                }

                return ApiResult<T>.Success(data);
            }

            var (errorMessage, validationErrors) = await ReadProblemAsync(response, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ApiResult<T>.NotFound(errorMessage);
            }

            return ApiResult<T>.Failure(response.StatusCode, errorMessage, validationErrors);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "API request failed for {Method} {BaseAddress}{Url}. StatusCode: {StatusCode}. Error: {Message}. InnerError: {InnerMessage}",
                method,
                _httpClient.BaseAddress,
                url,
                ex.StatusCode,
                ex.Message,
                ex.InnerException?.Message);
            return ApiResult<T>.Unavailable();
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                ex,
                "API request timed out for {Method} {BaseAddress}{Url}. Error: {Message}",
                method,
                _httpClient.BaseAddress,
                url,
                ex.Message);
            return ApiResult<T>.Unavailable();
        }
    }

    private async Task<ApiResult> SendNoContentAsync(
        HttpMethod method,
        string url,
        CancellationToken cancellationToken)
    {
        try
        {
            using var request = CreateRequest(method, url, null);
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return ApiResult.Success();
            }

            var (errorMessage, validationErrors) = await ReadProblemAsync(response, cancellationToken);
            return ApiResult.Failure(response.StatusCode, errorMessage, validationErrors);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "API request failed for {Method} {BaseAddress}{Url}. StatusCode: {StatusCode}. Error: {Message}. InnerError: {InnerMessage}",
                method,
                _httpClient.BaseAddress,
                url,
                ex.StatusCode,
                ex.Message,
                ex.InnerException?.Message);
            return ApiResult.Unavailable();
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError(
                ex,
                "API request timed out for {Method} {BaseAddress}{Url}. Error: {Message}",
                method,
                _httpClient.BaseAddress,
                url,
                ex.Message);
            return ApiResult.Unavailable();
        }
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string url, object? payload)
    {
        var request = new HttpRequestMessage(method, url);

        var token = _httpContextAccessor.HttpContext?.User.FindFirst(WebClaimTypes.AccessToken)?.Value;
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        if (payload is not null)
        {
            request.Content = JsonContent.Create(payload, options: JsonOptions);
        }

        return request;
    }

    private static async Task<(string Message, Dictionary<string, string[]> ValidationErrors)> ReadProblemAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var emptyErrors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return ("Sorğu zamanı xəta baş verdi.", emptyErrors);
        }

        try
        {
            var validationProblem = JsonSerializer.Deserialize<ValidationProblemDetails>(raw, JsonOptions);
            if (validationProblem is not null)
            {
                if (validationProblem.Errors.Count > 0)
                {
                    var errors = new Dictionary<string, string[]>(validationProblem.Errors, StringComparer.OrdinalIgnoreCase);
                    var messages = errors
                        .SelectMany(e => e.Value)
                        .Where(m => !string.IsNullOrWhiteSpace(m))
                        .ToList();

                    var combined = messages.Count > 0
                        ? string.Join(" ", messages)
                        : (validationProblem.Detail ?? "Göndərilən məlumatlar etibarsızdır.");

                    return (combined, errors);
                }

                if (!string.IsNullOrWhiteSpace(validationProblem.Detail))
                {
                    return (validationProblem.Detail, emptyErrors);
                }

                if (!string.IsNullOrWhiteSpace(validationProblem.Title))
                {
                    return (validationProblem.Title, emptyErrors);
                }
            }
        }
        catch (JsonException)
        {
            // Fall through when response body is not ProblemDetails JSON.
        }

        return ("Sorğu zamanı xəta baş verdi.", emptyErrors);
    }
}
