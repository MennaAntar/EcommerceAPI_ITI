using ECommerce.Common.DTOs.Order;
using ECommerce.Common.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.BLL.Interfaces.Services
{
    public interface IOrderService
    {
        Task<Result<OrderDto>> PlaceOrderAsync(string userId);
        Task<Result<IEnumerable<OrderDto>>> GetOrderHistoryAsync(string userId);
        Task<Result<OrderDto>> GetOrderDetailsAsync(string userId, int orderId);
    }
}
