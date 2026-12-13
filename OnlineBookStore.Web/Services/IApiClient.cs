using OnlineBookStore.Web.ViewModels;

namespace OnlineBookStore.Web.Services;

public interface IApiClient
{
    Task<ApiResult<PagedResultViewModel<BookViewModel>>> GetBooksAsync(BookFilterViewModel filter, CancellationToken cancellationToken = default);
    Task<ApiResult<BookViewModel>> GetBookByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<List<CategoryViewModel>>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}
