using Microsoft.AspNetCore.Mvc;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("v1/Customers")]
public class CustomersController : ControllerBase
{
    private readonly IAddressService _addressService;
    private readonly ICustomerService _customerService;

    public CustomersController(IAddressService addressService, ICustomerService customerService)
    {
        _addressService = addressService;
        _customerService = customerService;
    }

    [HttpGet("GetAddresses")]
    public async Task<ActionResult<List<AddressDto>>> GetAddresses(int customerId)
    {
        return Ok(await _addressService.GetCustomerAddresses(customerId));
    }

    [HttpGet("GetAddress")]
    public async Task<ActionResult<AddressDto>> GetAddress(int addressId)
    {
        return Ok(await _addressService.GetAddress(addressId));
    }

    [HttpPost("AddAddress")]
    public async Task<IActionResult> AddAddress(int customerId, SaveAddressDto address)
    {
        var newAddressId = await _addressService.AddAddress(customerId, address);
        return CreatedAtAction(nameof(GetAddress), new { addressId = newAddressId }, null);
    }

    [HttpPut("ChangeAddress")]
    public async Task<IActionResult> ChangeAddress(int addressId, SaveAddressDto address)
    {
        await _addressService.ChangeAddress(addressId, address);
        return NoContent();
    }

    [HttpDelete("DeleteAddress")]
    public async Task<IActionResult> DeleteAddress(int addressId)
    {
        await _addressService.DeleteAddress(addressId);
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
