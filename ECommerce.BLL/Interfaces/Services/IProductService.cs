using ECommerce.Common.DTOs.Product;
using ECommerce.Common.Helpers;
using ECommerce.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.BLL.Interfaces.Services
{
    public interface IProductService
    {
        Task<Result<PagedResult<ProductDto>>> GetProductsAsync(ProductFilterDto filter);
        Task<Result<ProductDto>> GetByIdAsync(int id);
        Task<Result<ProductDto>> CreateAsync(CreateProductDto dto);
        Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);
        Task<Result> DeleteAsync(int id);
        Task<Result<ProductDto>> UploadImageAsync(int id, string imageUrl);
    }
}
