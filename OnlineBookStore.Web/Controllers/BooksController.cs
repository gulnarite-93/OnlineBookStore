using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Web.Services;
using OnlineBookStore.Web.ViewModels;

namespace OnlineBookStore.Web.Controllers;

public class BooksController : Controller
{
    private readonly IApiClient _apiClient;

    public BooksController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] BookFilterViewModel filter, CancellationToken cancellationToken)
    {
        var booksTask = _apiClient.GetBooksAsync(filter, cancellationToken);
        var categoriesTask = _apiClient.GetCategoriesAsync(cancellationToken);

        await Task.WhenAll(booksTask, categoriesTask);

        var booksResult = await booksTask;
        var categoriesResult = await categoriesTask;

        var viewModel = new BooksIndexViewModel
        {
            Filter = filter,
            Categories = categoriesResult.IsSuccess && categoriesResult.Data is not null
                ? categoriesResult.Data
                : [],
            Books = booksResult.IsSuccess && booksResult.Data is not null
                ? booksResult.Data
                : new PagedResultViewModel<BookViewModel>
                {
                    Page = filter.Page,
                    PageSize = filter.PageSize
                },
            ErrorMessage = booksResult.IsSuccess ? null : booksResult.ErrorMessage
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var result = await _apiClient.GetBookByIdAsync(id, cancellationToken);

        if (result.IsNotFound)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            return View("NotFound");
        }

        if (!result.IsSuccess || result.Data is null)
        {
            ViewData["ErrorMessage"] = result.ErrorMessage ?? "Xidmət müvəqqəti əlçatmazdır.";
            return View("Unavailable");
        }

        return View(result.Data);
    }
}
