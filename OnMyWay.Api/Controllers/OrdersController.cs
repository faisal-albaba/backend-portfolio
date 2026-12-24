using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("v1/Orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost("PlaceOrder")]
    public async Task<IActionResult> PlaceOrder(int customerId, PlaceOrderDto dto)
    {
        var placedOrder = await _orderService.PlaceOrder(customerId, dto);
        return CreatedAtAction(nameof(GetOrderDetails), new { orderId = placedOrder.OrderId }, placedOrder);
    }

    [HttpGet("GetOrderDetails")]
    public async Task<ActionResult<OrderDetailsDto>> GetOrderDetails(int orderId)
    {
        var orderDetails = await _orderService.GetOrderDetails(orderId);
        return Ok(orderDetails);
    }

    [HttpGet("GetOrders")]
    public async Task<ActionResult<PagedResultDto<OrderSummaryDto>>> GetOrders(int customerId, [FromQuery] [Range(1, 100000)] int page = 1, [FromQuery] [AllowedValues(10, 20, 50)] int? pageSize = null)
    {
        var resolvedPageSize = pageSize ?? 20;
        var result = await _orderService.GetOrders(customerId, page, resolvedPageSize);
        return Ok(result);
    }

    [HttpPut("ChangeStatus")]
    public async Task<IActionResult> ChangeStatus(int orderId, ChangeOrderStatusDto dto)
    {
        await _orderService.ChangeStatus(orderId, dto);
        return NoContent();
    }
}
