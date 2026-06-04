using ECommerce.Common.DTOs.Category;
using ECommerce.Common.Results;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Interfaces.Reposetories;
using ECommerce.BLL.Interfaces.Services;
using ECommerce.DAL.UnitOfWork;

namespace ECommerce.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<IEnumerable<CategoryDto>>> GetAllAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllAsync();
        var dtos = categories.Select(MapToDto);
        return Result<IEnumerable<CategoryDto>>.Success(dtos);
    }

    public async Task<Result<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.NotFound($"Category with ID {id} not found.");
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        var exists = await _unitOfWork.Categories.ExistsAsync(c => c.Name == dto.Name);
        if (exists)
            return Result<CategoryDto>.Failure("A category with this name already exists.");

        var category = new Category { Name = dto.Name, Description = dto.Description };
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        return Result<CategoryDto>.Success(MapToDto(category), "Category created.", 201);
    }

    public async Task<Result<CategoryDto>> UpdateAsync(int id, EditCategoryDto dto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.NotFound($"Category with ID {id} not found.");

        var nameExists = await _unitOfWork.Categories.ExistsAsync(c => c.Name == dto.Name && c.Id != id);
        if (nameExists)
            return Result<CategoryDto>.Failure("A category with this name already exists.");

        category.Name = dto.Name;
        category.Description = dto.Description;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return Result<CategoryDto>.Success(MapToDto(category));
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(id);
        if (category == null)
            return Result.NotFound($"Category with ID {id} not found.");

        if (category.Products.Any())
            return Result.Failure("Cannot delete a category that has products.");

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success("Category deleted.");
    }

    public async Task<Result<CategoryDto>> UploadImageAsync(int id, string imageUrl)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
            return Result<CategoryDto>.NotFound($"Category with ID {id} not found.");

        category.ImageUrl = imageUrl;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
        return Result<CategoryDto>.Success(MapToDto(category));
    }

    private static CategoryDto MapToDto(Category c) => new CategoryDto
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description,
        ImageUrl = c.ImageUrl
    };
}
