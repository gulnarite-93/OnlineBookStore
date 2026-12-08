using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace OnlineBookStore.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ProblemDetails problemDetails;

        if (exception is DbUpdateConcurrencyException)
        {
            _logger.LogWarning(
                exception,
                "Concurrency conflict occurred for {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);

            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Məlumat ziddiyyəti",
                Detail = "Məlumat başqa istifadəçi tərəfindən dəyişdirilib. Zəhmət olmasa səhifəni yeniləyib yenidən cəhd edin.",
                Instance = httpContext.Request.Path
            };
        }
        else
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred for {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);

            problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Server xətası",
                Detail = "Gözlənilməz xəta baş verdi. Zəhmət olmasa bir az sonra yenidən cəhd edin.",
                Instance = httpContext.Request.Path
            };
        }

        httpContext.Response.StatusCode = problemDetails.Status!.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
