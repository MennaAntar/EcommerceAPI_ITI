using ECommerce.Common.DTOs.Order;
using ECommerce.Common.Results;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Interfaces;
using ECommerce.BLL.Interfaces.Services;
using ECommerce.DAL.UnitOfWork;
namespace ECommerce.BLL.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<OrderDto>> PlaceOrderAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        if (cart == null || !cart.Items.Any())
            return Result<OrderDto>.Failure("Your cart is empty.");

        foreach (var item in cart.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null || product.Stock < item.Quantity)
                return Result<OrderDto>.Failure(
                    $"Insufficient stock for product '{product?.Name ?? "Unknown"}'.");
        }

        var order = new Order
        {
            UserId = userId,
            TotalPrice = cart.TotalPrice,
            Items = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity
            }).ToList()
        };

        foreach (var item in cart.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            product!.Stock -= item.Quantity;
            _unitOfWork.Products.Update(product);
        }

        await _unitOfWork.Orders.AddAsync(order);

        cart.Items.Clear();
        _unitOfWork.Carts.Update(cart);

        await _unitOfWork.SaveChangesAsync();

        var placed = await _unitOfWork.Orders.GetOrderWithItemsAsync(order.Id, userId);
        return Result<OrderDto>.Success(MapToDto(placed!), "Order placed successfully.", 201);
    }

    public async Task<Result<IEnumerable<OrderDto>>> GetOrderHistoryAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.GetUserOrdersAsync(userId);
        var dtos = orders.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderDate = o.OrderDate,
            Status = o.Status.ToString(),
            TotalPrice = o.TotalPrice,
            ItemsCount = o.Items.Count
        }).ToList();
        return Result<IEnumerable<OrderDto>>.Success(dtos);
    }

    public async Task<Result<OrderDto>> GetOrderDetailsAsync(string userId, int orderId)
    {
        var order = await _unitOfWork.Orders.GetOrderWithItemsAsync(orderId, userId);
        if (order == null)
            return Result<OrderDto>.NotFound($"Order with ID {orderId} not found.");
        return Result<OrderDto>.Success(MapToDto(order));
    }

    private static OrderDto MapToDto(Order o) => new OrderDto
    {
        Id = o.Id,
        OrderDate = o.OrderDate,
        Status = o.Status.ToString(),
        TotalPrice = o.TotalPrice,

        Items = o.Items.Select(i => new OrderItemDto
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            SubTotal = i.SubTotal
        }).ToList()
    };
}
