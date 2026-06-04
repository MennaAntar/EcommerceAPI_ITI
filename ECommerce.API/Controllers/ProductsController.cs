using ECommerce.Common.DTOs.Product;
using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public class ProductsController : BaseController
{
    private readonly IProductService _productService;
    private readonly IImageService _imageService;

    public ProductsController(IProductService productService, IImageService imageService)
    {
        _productService = productService;
        _imageService = imageService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilterDto filter)
        => HandleResult(await _productService.GetProductsAsync(filter));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => HandleResult(await _productService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        => HandleResult(await _productService.CreateAsync(dto));

    [HttpPut("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        => HandleResult(await _productService.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
        => HandleResult(await _productService.DeleteAsync(id));

    [HttpPost("{id:int}/image")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { Errors = new[] { "No file provided." } });

        var uploadResult = await _imageService.UploadImageAsync(file.OpenReadStream(), file.FileName, "products");
        if (!uploadResult.IsSuccess)
            return HandleResult(uploadResult);

        var result = await _productService.UploadImageAsync(id, uploadResult.Data!);
        return HandleResult(result);
    }
}
