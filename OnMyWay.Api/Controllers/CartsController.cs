using Microsoft.AspNetCore.Mvc;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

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
        var cart = await _cartService.GetCart(customerId);
        if (cart is null)
        {
            return Ok(new CartDto
            {
                CustomerId = customerId,
                StoreId = null,
                StoreName = null,
                Lines = new List<CartLineDto>(),
                DeliveryFee = 0
            });
        }
        return Ok(cart);
    }

    [HttpPost("AddLine")]
    public async Task<IActionResult> AddLine(int customerId, AddCartLineDto dto)
    {
        try
        {
            await _cartService.AddLine(customerId, dto);
            var cart = await _cartService.GetCart(customerId);
            return CreatedAtAction(nameof(GetCart), new { customerId }, cart);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (BusinessRuleException ex)
        {
            return UnprocessableEntity(ex.Message);
        }
        catch (ConflictException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPut("ChangeQuantity")]
    public async Task<IActionResult> ChangeQuantity(int cartLineId, ChangeCartLineDto dto)
    {
        try
        {
            await _cartService.ChangeQuantity(cartLineId, dto);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("RemoveLine")]
    public async Task<IActionResult> RemoveLine(int cartLineId)
    {
        try
        {
            await _cartService.RemoveLine(cartLineId);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("EmptyCart")]
    public async Task<IActionResult> EmptyCart(int customerId)
    {
        try
        {
            await _cartService.EmptyCart(customerId);
            return NoContent();
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }
}
