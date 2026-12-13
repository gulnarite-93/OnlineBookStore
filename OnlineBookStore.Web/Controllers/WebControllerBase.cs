using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Web.Services;
using OnlineBookStore.Web.ViewModels.Auth;

namespace OnlineBookStore.Web.Controllers;

public abstract class WebControllerBase : Controller
{
    protected async Task SignInUserAsync(AuthResponseViewModel auth)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, auth.FullName),
            new(ClaimTypes.Email, auth.Email),
            new(ClaimTypes.Role, auth.Role),
            new(WebClaimTypes.AccessToken, auth.Token)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var expiresAtUtc = auth.ExpiresAt.Kind == DateTimeKind.Local
            ? auth.ExpiresAt.ToUniversalTime()
            : DateTime.SpecifyKind(auth.ExpiresAt, DateTimeKind.Utc);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = false,
            AllowRefresh = false,
            ExpiresUtc = new DateTimeOffset(expiresAtUtc)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);
    }

    protected async Task<IActionResult> HandleUnauthorizedAsync(string? returnUrl = null)
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["ErrorMessage"] = "Sessiyanın müddəti bitib, yenidən daxil olun.";

        var safeReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null;
        return RedirectToAction("Login", "Account", new { returnUrl = safeReturnUrl });
    }

    protected IActionResult RedirectToLocal(string? returnUrl)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Books");
    }

    protected void ApplyApiErrors(Dictionary<string, string[]> validationErrors, string? errorMessage)
    {
        if (validationErrors.Count > 0)
        {
            foreach (var entry in validationErrors)
            {
                foreach (var message in entry.Value)
                {
                    ModelState.AddModelError(entry.Key, message);
                }
            }

            return;
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            ModelState.AddModelError(string.Empty, errorMessage);
        }
    }
}
