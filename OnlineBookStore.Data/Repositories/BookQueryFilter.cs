namespace OnlineBookStore.Data.Repositories;

public record BookQueryFilter(
    string? Search,
    int? CategoryId,
    int? AuthorId,
    decimal? MinPrice,
    decimal? MaxPrice,
    bool InStockOnly,
    string SortBy,
    bool SortDescending,
    int Page,
    int PageSize);
