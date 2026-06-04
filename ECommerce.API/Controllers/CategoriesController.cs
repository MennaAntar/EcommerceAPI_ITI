using ECommerce.Common.DTOs.Category;
using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;
public class CategoriesController : BaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IImageService _imageService;

    public CategoriesController(ICategoryService categoryService, IImageService imageService)
    {
        _categoryService = categoryService;
        _imageService = imageService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => HandleResult(await _categoryService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => HandleResult(await _categoryService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        => HandleResult(await _categoryService.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] EditCategoryDto dto)
        => HandleResult(await _categoryService.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
        => HandleResult(await _categoryService.DeleteAsync(id));

    [HttpPost("{id:int}/image")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { Errors = new[] { "No file provided." } });

        var uploadResult = await _imageService.UploadImageAsync(file.OpenReadStream(), file.FileName, "categories");
        if (!uploadResult.IsSuccess)
            return HandleResult(uploadResult);

        var result = await _categoryService.UploadImageAsync(id, uploadResult.Data!);
        return HandleResult(result);
    }
}
