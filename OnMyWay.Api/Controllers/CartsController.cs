using Microsoft.AspNetCore.Mvc;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CartsController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartsController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet("GetCart")]
    public async Task<ActionResult<CartDto>> GetCart(int customerId)
    {
        return Ok(await _cartService.GetCart(customerId));
    }

    [HttpPost("AddLine")]
    public async Task<IActionResult> AddLine(int customerId, AddCartLineDto dto)
    {
        await _cartService.AddLine(customerId, dto);
        var cart = await _cartService.GetCart(customerId);
        return CreatedAtAction(nameof(GetCart), new { customerId }, cart);
    }

    [HttpPut("ChangeQuantity")]
    public async Task<IActionResult> ChangeQuantity(int cartLineId, ChangeCartLineDto dto)
    {
        await _cartService.ChangeQuantity(cartLineId, dto);
        return NoContent();
    }

    [HttpDelete("RemoveLine")]
    public async Task<IActionResult> RemoveLine(int cartLineId)
    {
        await _cartService.RemoveLine(cartLineId);
        return NoContent();
    }

    [HttpDelete("EmptyCart")]
    public async Task<IActionResult> EmptyCart(int customerId)
    {
        await _cartService.EmptyCart(customerId);
        return NoContent();
    }
}
