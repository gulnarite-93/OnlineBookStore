using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using OnlineBookStore.Web.ViewModels;

namespace OnlineBookStore.Web.Services;

public class ApiClient : IApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(HttpClient httpClient, ILogger<ApiClient> logger)
    {
        _httpClient = httpClient;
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
        return await SendGetAsync<PagedResultViewModel<BookViewModel>>(url, cancellationToken);
    }

    public async Task<ApiResult<BookViewModel>> GetBookByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendGetAsync<BookViewModel>($"/api/books/{id}", cancellationToken);
    }

    public async Task<ApiResult<List<CategoryViewModel>>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await SendGetAsync<List<CategoryViewModel>>("/api/categories", cancellationToken);
    }

    private async Task<ApiResult<T>> SendGetAsync<T>(string url, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
                if (data is null)
                {
                    return ApiResult<T>.Failure(HttpStatusCode.InternalServerError, "Xidmət cavabı oxunarkən xəta baş verdi.");
                }

                return ApiResult<T>.Success(data);
            }

            var errorMessage = await ReadProblemMessageAsync(response, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return ApiResult<T>.NotFound(errorMessage);
            }

            return ApiResult<T>.Failure(response.StatusCode, errorMessage);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "API request failed for {Url}", url);
            return ApiResult<T>.Unavailable();
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(ex, "API request timed out for {Url}", url);
            return ApiResult<T>.Unavailable();
        }
    }

    private static async Task<string> ReadProblemMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return "Sorğu zamanı xəta baş verdi.";
        }

        try
        {
            var validationProblem = JsonSerializer.Deserialize<ValidationProblemDetails>(raw, JsonOptions);
            if (validationProblem is not null)
            {
                if (validationProblem.Errors.Count > 0)
                {
                    var messages = validationProblem.Errors
                        .SelectMany(e => e.Value)
                        .Where(m => !string.IsNullOrWhiteSpace(m))
                        .ToList();

                    if (messages.Count > 0)
                    {
                        return string.Join(" ", messages);
                    }
                }

                if (!string.IsNullOrWhiteSpace(validationProblem.Detail))
                {
                    return validationProblem.Detail;
                }

                if (!string.IsNullOrWhiteSpace(validationProblem.Title))
                {
                    return validationProblem.Title;
                }
            }
        }
        catch (JsonException)
        {
            // Fall through to generic message when body is not ProblemDetails JSON.
        }

        return "Sorğu zamanı xəta baş verdi.";
    }
}
