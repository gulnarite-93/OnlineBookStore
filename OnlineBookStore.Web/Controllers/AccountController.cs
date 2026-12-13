using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Web.Services;
using OnlineBookStore.Web.ViewModels.Auth;

namespace OnlineBookStore.Web.Controllers;

public class AccountController : WebControllerBase
{
    private readonly IApiClient _apiClient;

    public AccountController(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
    {
        var result = await _apiClient.LoginAsync(model, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            ApplyApiErrors(result.ValidationErrors, result.ErrorMessage);
            return View(model);
        }

        await SignInUserAsync(result.Data);
        TempData["SuccessMessage"] = "Hesabınıza uğurla daxil oldunuz.";
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToLocal(returnUrl);
        }

        return View(new RegisterViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _apiClient.RegisterAsync(model, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            ApplyApiErrors(result.ValidationErrors, result.ErrorMessage);
            return View(model);
        }

        await SignInUserAsync(result.Data);
        TempData["SuccessMessage"] = "Qeydiyyat uğurla tamamlandı.";
        return RedirectToLocal(model.ReturnUrl);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "Hesabdan çıxış etdiniz.";
        return RedirectToAction("Index", "Books");
    }
}
