using ECommerce.Common.Helpers;
using ECommerce.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DAL.Interfaces.Reposetories
{
    public interface IProductRepo:IGenericRepo<Product>
    {
        Task<PagedResult<Product>> GetProductsAsync(int? categoryId, string? name, int pageNumber, int pageSize);
        Task<Product?> GetProductWithCategoryAsync(int id);
    }
}
