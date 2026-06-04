using ECommerce.BLL.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;
[Authorize]
public class OrdersController : BaseController
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService) => _orderService = orderService;

    [HttpPost]
    public async Task<IActionResult> PlaceOrder()
        => HandleResult(await _orderService.PlaceOrderAsync(GetUserId()));

    [HttpGet]
    public async Task<IActionResult> GetOrders()
        => HandleResult(await _orderService.GetOrderHistoryAsync(GetUserId()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderDetails(int id)
        => HandleResult(await _orderService.GetOrderDetailsAsync(GetUserId(), id));
}
