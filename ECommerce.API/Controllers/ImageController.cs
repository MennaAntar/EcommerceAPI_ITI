using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;
[Authorize(Policy = "AdminOnly")]
public class ImageController : BaseController
{
    private readonly IImageService _imageService;

    public ImageController(IImageService imageService) => _imageService = imageService;

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { Errors = new[] { "No file provided." } });

        var result = await _imageService.UploadImageAsync(file.OpenReadStream(), file.FileName, "general");
        return HandleResult(result);
    }
}
