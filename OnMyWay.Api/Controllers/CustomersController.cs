using Microsoft.AspNetCore.Mvc;
using OnMyWay.Service;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IAddressService _addressService;
    private readonly ICustomerService _customerService;

    public CustomersController(IAddressService addressService, ICustomerService customerService)
    {
        _addressService = addressService;
        _customerService = customerService;
    }

    [HttpGet("{userId}/addresses")]
    public async Task<ActionResult<List<AddressDto>>> GetCustomerAddresses([FromRoute] int userId)
    {
        return Ok(await _addressService.GetCustomerAddresses(userId));
    }

    [HttpGet("addresses/{id}")]
    public async Task<ActionResult<AddressDto>> GetAddress([FromRoute] int id)
    {
        return Ok(await _addressService.GetAddress(id));
    }

    [HttpPost("{userId}/addresses")]
    public async Task<IActionResult> AddAddress([FromRoute] int userId, SaveAddressDto address)
    {
        var newAddressId = await _addressService.AddAddress(userId, address);
        return CreatedAtAction(nameof(GetAddress), new { id = newAddressId }, null);
    }

    [HttpPut("addresses/{id}")]
    public async Task<IActionResult> ChangeAddress([FromRoute] int id, SaveAddressDto address)
    {
        await _addressService.ChangeAddress(id, address);
        return NoContent();
    }

    [HttpDelete("addresses/{id}")]
    public async Task<IActionResult> DeleteAddress([FromRoute] int id)
    {
        await _addressService.DeleteAddress(id);
        return NoContent();
    }

    [HttpPost("AddCustomer")]
    public async Task<IActionResult> AddCustomer(SaveCustomerDto dto)
    {
        var customerId = await _customerService.AddCustomer(dto);
        return CreatedAtAction(nameof(GetCustomer), new { customerId }, null);
    }

    [HttpGet("GetCustomer")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(int customerId)
    {
        return Ok(await _customerService.GetCustomer(customerId));
    }

    [HttpPut("ChangeCustomer")]
    public async Task<IActionResult> ChangeCustomer(int customerId, SaveCustomerDto dto)
    {
        await _customerService.ChangeCustomer(customerId, dto);
        return NoContent();
    }
}
