using ECommerce.Common.DTOs.Product;
using ECommerce.Common.Helpers;
using ECommerce.Common.Results;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Interfaces;
using ECommerce.BLL.Interfaces.Services;
using ECommerce.DAL.UnitOfWork;

namespace ECommerce.BLL.Services;
public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<PagedResult<ProductDto>>> GetProductsAsync(ProductFilterDto filter)
    {
        var result = await _unitOfWork.Products.GetProductsAsync(
            filter.CategoryId, filter.Name, filter.PageNumber, filter.PageSize);

        var dtos = PagedResult<ProductDto>.Create(
            result.Items.Select(MapToDto),
            result.TotalCount,
            result.PageNumber,
            result.PageSize);

        return Result<PagedResult<ProductDto>>.Success(dtos);
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
        if (product == null)
            return Result<ProductDto>.NotFound($"Product with ID {id} not found.");
        return Result<ProductDto>.Success(MapToDto(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var categoryExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return Result<ProductDto>.NotFound($"Category with ID {dto.CategoryId} not found.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        var created = await _unitOfWork.Products.GetProductWithCategoryAsync(product.Id);
        return Result<ProductDto>.Success(MapToDto(created!), "Product created.", 201);
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return Result<ProductDto>.NotFound($"Product with ID {id} not found.");

        var categoryExists = await _unitOfWork.Categories.ExistsAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return Result<ProductDto>.NotFound($"Category with ID {dto.CategoryId} not found.");

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
        return Result<ProductDto>.Success(MapToDto(updated!));
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
            return Result.NotFound($"Product with ID {id} not found.");

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success("Product deleted.");
    }

    public async Task<Result<ProductDto>> UploadImageAsync(int id, string imageUrl)
    {
        var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
        if (product == null)
            return Result<ProductDto>.NotFound($"Product with ID {id} not found.");

        product.ImageUrl = imageUrl;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
        return Result<ProductDto>.Success(MapToDto(product));
    }

    private static ProductDto MapToDto(Product p) => new ProductDto
    {
        Id = p.Id,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        StockQuantity = p.Stock,
        ImageUrl = p.ImageUrl,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? ""
    };
}
