using ECommerce.Common.DTOs.Cart;
using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;
[Authorize]
public class CartController : BaseController
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService) => _cartService = cartService;

    [HttpGet]
    public async Task<IActionResult> GetCart()
        => HandleResult(await _cartService.GetCartAsync(GetUserId()));

    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
        => HandleResult(await _cartService.AddToCartAsync(GetUserId(), dto));

    [HttpPut]
    public async Task<IActionResult> UpdateCartItem([FromBody] EditCartDto dto)
        => HandleResult(await _cartService.UpdateCartItemAsync(GetUserId(), dto));

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
        => HandleResult(await _cartService.RemoveFromCartAsync(GetUserId(), productId));
}
