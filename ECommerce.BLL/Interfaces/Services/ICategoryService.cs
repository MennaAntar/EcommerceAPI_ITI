using ECommerce.Common.DTOs.Category;
using ECommerce.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.BLL.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryDto>>> GetAllAsync();
        Task<Result<CategoryDto>> GetByIdAsync(int id);
        Task<Result<CategoryDto>> CreateAsync(CreateCategoryDto dto);
        Task<Result<CategoryDto>> UpdateAsync(int id, EditCategoryDto dto);
        Task<Result> DeleteAsync(int id);
        Task<Result<CategoryDto>> UploadImageAsync(int id, string imageUrl);
    }
}
