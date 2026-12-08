using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Business.Common;

namespace OnlineBookStore.Api.Controllers;

[ApiController]
public abstract class CatalogControllerBase : ControllerBase
{
    protected string GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("İstifadəçi identifikasiyası tapılmadı.");
    }

    protected IActionResult HandleResult(ServiceResult result)
    {
        if (result.IsSuccess)
        {
            return NoContent();
        }

        return MapError(result);
    }

    protected IActionResult HandleResult<T>(ServiceResult<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(result.Data);
        }

        return MapError(result);
    }

    protected IActionResult MapError(ServiceResult result)
    {
        var (statusCode, title) = result.ErrorType switch
        {
            ServiceErrorType.NotFound => (StatusCodes.Status404NotFound, "Tapılmadı"),
            ServiceErrorType.Unauthorized => (StatusCodes.Status401Unauthorized, "İcazəsiz giriş"),
            ServiceErrorType.Forbidden => (StatusCodes.Status403Forbidden, "Giriş qadağandır"),
            ServiceErrorType.Conflict => (StatusCodes.Status409Conflict, "Məlumat ziddiyyəti"),
            _ => (StatusCodes.Status400BadRequest, "Yanlış sorğu")
        };

        var logger = HttpContext.RequestServices.GetService<ILogger<CatalogControllerBase>>();
        logger?.LogWarning(
            "Request {Method} {Path} failed with status {StatusCode}: {ErrorMessage}",
            HttpContext.Request.Method,
            HttpContext.Request.Path,
            statusCode,
            result.ErrorMessage);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = result.ErrorMessage,
            Instance = HttpContext.Request.Path
        };

        return new ObjectResult(problemDetails) { StatusCode = statusCode };
    }
}
