using Microsoft.AspNetCore.Mvc;

namespace OnlineBookStore.Web.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewData["Title"] = "Daxil ol";
        ViewData["Heading"] = "Daxil ol";
        return View("ComingSoon");
    }

    [HttpGet]
    public IActionResult Register()
    {
        ViewData["Title"] = "Qeydiyyat";
        ViewData["Heading"] = "Qeydiyyat";
        return View("ComingSoon");
    }
}
