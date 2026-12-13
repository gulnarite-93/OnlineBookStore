using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Web.Services;
using OnlineBookStore.Web.ViewModels.Cart;

namespace OnlineBookStore.Web.Controllers;

[Authorize]
public class CartController : WebControllerBase
{
    private readonly IApiClient _apiClient;

    public CartController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _apiClient.GetCartAsync(cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        if (!result.IsSuccess || result.Data is null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Səbət yüklənərkən xəta baş verdi.";
            return View(new CartViewModel());
        }

        return View(result.Data);
    }

    [HttpGet]
    public IActionResult Add() => RedirectToAction("Index", "Books");

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AddToCartViewModel model, CancellationToken cancellationToken)
    {
        var result = await _apiClient.AddToCartAsync(model.BookId, model.Quantity, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(model.ReturnUrl);
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Kitab səbətə əlavə olundu.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Kitab səbətə əlavə edilmədi.";
        }

        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantity(int bookId, int quantity, CancellationToken cancellationToken)
    {
        var result = await _apiClient.UpdateCartItemAsync(bookId, quantity, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action("Index", "Cart"));
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Səbət yeniləndi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Miqdar yenilənmədi.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Remove(int bookId, CancellationToken cancellationToken)
    {
        var result = await _apiClient.RemoveCartItemAsync(bookId, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action("Index", "Cart"));
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Kitab səbətdən çıxarıldı.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Kitab səbətdən çıxarılmadı.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        var result = await _apiClient.ClearCartAsync(cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action("Index", "Cart"));
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Səbət təmizləndi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Səbət təmizlənmədi.";
        }

        return RedirectToAction(nameof(Index));
    }
}
