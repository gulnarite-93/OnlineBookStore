using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Business.Common;

namespace OnlineBookStore.Api.Controllers;

[ApiController]
public abstract class CatalogControllerBase : ControllerBase
{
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
        return result.ErrorType == ServiceErrorType.NotFound
            ? NotFound(new { message = result.ErrorMessage })
            : BadRequest(new { message = result.ErrorMessage });
    }
}
