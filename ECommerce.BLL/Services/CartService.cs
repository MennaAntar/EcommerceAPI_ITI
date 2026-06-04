using ECommerce.Common.DTOs.Cart;
using ECommerce.Common.Results;
using ECommerce.DAL.Data.Models;
using ECommerce.DAL.Interfaces;
using ECommerce.BLL.Interfaces.Services;
using ECommerce.DAL.UnitOfWork;

namespace ECommerce.BLL.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;

    public CartService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Result<CartDto>> GetCartAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        if (cart == null)
            return Result<CartDto>.Success(new CartDto
            {
                Items = new List<CartItemDto>(),
                CartId = 0
            });
        return Result<CartDto>.Success(MapToDto(cart));
    }

    public async Task<Result<CartDto>> AddToCartAsync(string userId, AddToCartDto dto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null)
            return Result<CartDto>.NotFound($"Product with ID {dto.ProductId} not found.");

        if (product.Stock < dto.Quantity)
            return Result<CartDto>.Failure($"Insufficient stock. Available: {product.Stock}.");

        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _unitOfWork.Carts.AddAsync(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (existingItem != null)
        {
            existingItem.Quantity += dto.Quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                CartId = cart.Id,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
            });
        }

        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        return Result<CartDto>.Success(MapToDto(updated!));
    }

    public async Task<Result<CartDto>> UpdateCartItemAsync(string userId, EditCartDto dto)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        if (cart == null)
            return Result<CartDto>.NotFound("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.ProductId == dto.ProductId);
        if (item == null)
            return Result<CartDto>.NotFound($"Product with ID {dto.ProductId} is not in the cart.");

        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product!.Stock < dto.Quantity)
            return Result<CartDto>.Failure($"Insufficient stock. Available: {product.Stock}.");

        item.Quantity = dto.Quantity;
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();

        var updated = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        return Result<CartDto>.Success(MapToDto(updated!));
    }

    public async Task<Result> RemoveFromCartAsync(string userId, int productId)
    {
        var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
        if (cart == null)
            return Result.NotFound("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            return Result.NotFound($"Product with ID {productId} is not in the cart.");

        cart.Items.Remove(item);
        _unitOfWork.Carts.Update(cart);
        await _unitOfWork.SaveChangesAsync();
        return Result.Success("Item removed from cart.");
    }

    private static CartDto MapToDto(Cart cart) => new CartDto
    {
        Items = cart.Items.Select(i => new CartItemDto
        {
            ProductId = i.ProductId,
            Quantity = i.Quantity
        }).ToList()
    };
}
