using ECommerce.Common.DTOs.Cart;
using ECommerce.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.BLL.Interfaces.Services
{
    public interface ICartService
    {
        Task<Result<CartDto>> GetCartAsync(string userId);
        Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto);
        Task<Result<CartDto>> UpdateCartItemAsync(string userId, EditCartDto dto);
        Task<Result> RemoveFromCartAsync(string userId, int productId);
    }
}
