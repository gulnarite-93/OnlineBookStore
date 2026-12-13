using OnlineBookStore.Web.ViewModels;
using OnlineBookStore.Web.ViewModels.Auth;
using OnlineBookStore.Web.ViewModels.Cart;

namespace OnlineBookStore.Web.Services;

public interface IApiClient
{
    Task<ApiResult<PagedResultViewModel<BookViewModel>>> GetBooksAsync(BookFilterViewModel filter, CancellationToken cancellationToken = default);
    Task<ApiResult<BookViewModel>> GetBookByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<List<CategoryViewModel>>> GetCategoriesAsync(CancellationToken cancellationToken = default);

    Task<ApiResult<AuthResponseViewModel>> LoginAsync(LoginViewModel model, CancellationToken cancellationToken = default);
    Task<ApiResult<AuthResponseViewModel>> RegisterAsync(RegisterViewModel model, CancellationToken cancellationToken = default);

    Task<ApiResult<CartViewModel>> GetCartAsync(CancellationToken cancellationToken = default);
    Task<ApiResult<CartViewModel>> AddToCartAsync(int bookId, int quantity, CancellationToken cancellationToken = default);
    Task<ApiResult<CartViewModel>> UpdateCartItemAsync(int bookId, int quantity, CancellationToken cancellationToken = default);
    Task<ApiResult> RemoveCartItemAsync(int bookId, CancellationToken cancellationToken = default);
    Task<ApiResult> ClearCartAsync(CancellationToken cancellationToken = default);
}
