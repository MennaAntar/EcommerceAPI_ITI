using ECommerce.Common.Results;
using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;

namespace ECommerce.BLL.Services;

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _env;

    public ImageService(IWebHostEnvironment env) => _env = env;

    public async Task<Result<string>> UploadImageAsync(Stream fileStream, string fileName, string folder)
    {
        var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", folder);
        Directory.CreateDirectory(uploadsFolder);

        var extension = Path.GetExtension(fileName).ToLower();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        if (!allowedExtensions.Contains(extension))
            return Result<string>.Failure("Only image files (jpg, jpeg, png, webp, gif) are allowed.");

        var uniqueFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await fileStream.CopyToAsync(stream);

        var relativeUrl = $"/uploads/{folder}/{uniqueFileName}";
        return Result<string>.Success(relativeUrl, "Image uploaded successfully.");
    }
}
