using ECommerce.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.DAL.Interfaces.Reposetories
{
    public interface ICartRepo:IGenericRepo<Cart>
    {
        Task<Cart?> GetCartWithItemsAsync(string userId);
        Task<CartItem?> GetCartItemAsync(int cartId, int productId);
    }
}
