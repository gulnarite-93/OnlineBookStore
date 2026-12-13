using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Web.Services;
using OnlineBookStore.Web.ViewModels.Cart;
using OnlineBookStore.Web.ViewModels.Orders;

namespace OnlineBookStore.Web.Controllers;

[Authorize]
public class OrdersController : WebControllerBase
{
    private readonly IApiClient _apiClient;

    public OrdersController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await _apiClient.GetMyOrdersAsync(cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        if (!result.IsSuccess || result.Data is null)
        {
            return UnavailableView(result.ErrorMessage);
        }

        var orders = result.Data
            .OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id)
            .ToList();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var orderResult = await _apiClient.GetMyOrderByIdAsync(id, cancellationToken);
        if (orderResult.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        if (orderResult.IsNotFound || orderResult.StatusCode == HttpStatusCode.Forbidden)
        {
            return OrderNotFoundView();
        }

        if (!orderResult.IsSuccess || orderResult.Data is null)
        {
            return UnavailableView(orderResult.ErrorMessage);
        }

        var paymentsResult = await _apiClient.GetOrderPaymentsAsync(id, cancellationToken);
        if (paymentsResult.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        var payments = paymentsResult.IsSuccess && paymentsResult.Data is not null
            ? paymentsResult.Data
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.PaymentId)
                .ToList()
            : [];

        var viewModel = new OrderDetailsViewModel
        {
            Order = orderResult.Data,
            Payments = payments,
            PaymentsErrorMessage = paymentsResult.IsSuccess ? null : paymentsResult.ErrorMessage
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        var cartResult = await _apiClient.GetCartAsync(cancellationToken);
        if (cartResult.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        if (!cartResult.IsSuccess || cartResult.Data is null)
        {
            return UnavailableView(cartResult.ErrorMessage);
        }

        if (cartResult.Data.Items.Count == 0)
        {
            TempData["ErrorMessage"] = "Səbətiniz boşdur.";
            return RedirectToAction("Index", "Cart");
        }

        return View(new CheckoutViewModel { Cart = cartResult.Data });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Cart = await LoadCartSafeAsync(cancellationToken);
            return View(model);
        }

        var result = await _apiClient.CreateOrderAsync(model.ShippingAddress, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action(nameof(Checkout)));
        }

        if (result.IsSuccess && result.Data is not null)
        {
            TempData["SuccessMessage"] = $"#{result.Data.Id} nömrəli sifarişiniz yaradıldı. Ödənişi tamamlaya bilərsiniz.";
            return RedirectToAction(nameof(Pay), new { id = result.Data.Id });
        }

        ApplyApiErrors(result.ValidationErrors, result.ErrorMessage);
        model.Cart = await LoadCartSafeAsync(cancellationToken);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Pay(int id, CancellationToken cancellationToken)
    {
        var orderResult = await _apiClient.GetMyOrderByIdAsync(id, cancellationToken);
        if (orderResult.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Request.Path + Request.QueryString);
        }

        if (orderResult.IsNotFound || orderResult.StatusCode == HttpStatusCode.Forbidden)
        {
            return OrderNotFoundView();
        }

        if (!orderResult.IsSuccess || orderResult.Data is null)
        {
            return UnavailableView(orderResult.ErrorMessage);
        }

        if (!orderResult.Data.IsPending)
        {
            TempData["ErrorMessage"] = "Yalnız gözləmədə olan sifariş ödənilə bilər.";
            return RedirectToAction(nameof(Details), new { id });
        }

        return View(new PayViewModel
        {
            OrderId = id,
            Order = orderResult.Data
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int id, PayViewModel model, CancellationToken cancellationToken)
    {
        model.OrderId = id;

        // Clear any raw attempted values so card inputs are never re-populated from ModelState,
        // while letting API validation provide consistent Azerbaijani messages.
        ModelState.Clear();

        var result = await _apiClient.PayOrderAsync(id, model, cancellationToken);

        ClearSensitiveCardFields(model);

        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action(nameof(Pay), new { id }));
        }

        if (result.IsNotFound || result.StatusCode == HttpStatusCode.Forbidden)
        {
            return OrderNotFoundView();
        }

        if (result.IsSuccess && result.Data is not null)
        {
            TempData["SuccessMessage"] = $"Ödəniş uğurla tamamlandı. Əməliyyat kodu: {result.Data.TransactionReference}";
            return RedirectToAction(nameof(Details), new { id });
        }

        ApplyApiErrors(result.ValidationErrors, result.ErrorMessage);

        var orderResult = await _apiClient.GetMyOrderByIdAsync(id, cancellationToken);
        if (orderResult.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action(nameof(Pay), new { id }));
        }

        if (orderResult.IsNotFound || orderResult.StatusCode == HttpStatusCode.Forbidden)
        {
            return OrderNotFoundView();
        }

        if (!orderResult.IsSuccess || orderResult.Data is null)
        {
            return UnavailableView(orderResult.ErrorMessage);
        }

        if (!orderResult.Data.IsPending)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Yalnız gözləmədə olan sifariş ödənilə bilər.";
            return RedirectToAction(nameof(Details), new { id });
        }

        model.Order = orderResult.Data;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken)
    {
        var result = await _apiClient.CancelOrderAsync(id, cancellationToken);
        if (result.IsUnauthorized)
        {
            return await HandleUnauthorizedAsync(Url.Action(nameof(Details), new { id }));
        }

        if (result.IsNotFound || result.StatusCode == HttpStatusCode.Forbidden)
        {
            return OrderNotFoundView();
        }

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "Sifariş ləğv edildi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Sifariş ləğv edilmədi.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<CartViewModel> LoadCartSafeAsync(CancellationToken cancellationToken)
    {
        var cartResult = await _apiClient.GetCartAsync(cancellationToken);
        return cartResult.IsSuccess && cartResult.Data is not null
            ? cartResult.Data
            : new CartViewModel();
    }

    private static void ClearSensitiveCardFields(PayViewModel model)
    {
        model.CardNumber = string.Empty;
        model.Cvv = string.Empty;
        model.ExpiryMonth = null;
        model.ExpiryYear = null;
    }

    private IActionResult OrderNotFoundView()
    {
        Response.StatusCode = StatusCodes.Status404NotFound;
        return View("NotFound");
    }

    private IActionResult UnavailableView(string? errorMessage)
    {
        ViewData["ErrorMessage"] = errorMessage ?? "Xidmət müvəqqəti əlçatmazdır.";
        return View("~/Views/Books/Unavailable.cshtml");
    }
}
