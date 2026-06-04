using System.Security.Claims;
using ECommerce.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public abstract class BaseController : ControllerBase
{
    protected string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new UnauthorizedAccessException("User ID not found in token.");

    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.Data, result.Message });

        return result.StatusCode switch
        {
            404 => NotFound(new { Errors = result.Errors }),
            401 => Unauthorized(new { Errors = result.Errors }),
            _ => BadRequest(new { Errors = result.Errors })
        };
    }

    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
            return StatusCode(result.StatusCode, new { result.Message });

        return result.StatusCode switch
        {
            404 => NotFound(new { Errors = result.Errors }),
            401 => Unauthorized(new { Errors = result.Errors }),
            _ => BadRequest(new { Errors = result.Errors })
        };
    }
}
