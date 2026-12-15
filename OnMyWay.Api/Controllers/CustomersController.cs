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
    public Task<List<AddressDto>> GetCustomerAddresses([FromRoute] int userId)
    {
        return _addressService.GetCustomerAddresses(userId);
    }

    [HttpGet("addresses/{id}")]
    public Task<AddressDto> GetAddress([FromRoute] int id)
    {
        return _addressService.GetAddress(id);
    }

    [HttpPost("{userId}/addresses")]
    public async Task<int> AddAddress([FromRoute] int userId, SaveAddressDto address)
    {
        return await _addressService.AddAddress(userId, address);
    }

    [HttpPut("addresses/{id}")]
    public async Task ChangeAddress([FromRoute] int id, SaveAddressDto address)
    {
        await _addressService.ChangeAddress(id, address);
    }

    [HttpDelete("addresses/{id}")]
    public Task DeleteAddress([FromRoute] int id)
    {
        return _addressService.DeleteAddress(id);
    }

    [HttpPost("AddCustomer")]
    public async Task<IActionResult> AddCustomer(SaveCustomerDto dto)
    {
        var customerId = await _customerService.AddCustomer(dto);
        return Created($"/v1/Customers/GetCustomer?customerId={customerId}", new { CustomerId = customerId });
    }

    [HttpGet("GetCustomer")]
    public async Task<IActionResult> GetCustomer(int customerId)
    {
        var customer = await _customerService.GetCustomer(customerId);
        return Ok(customer);
    }

    [HttpPut("ChangeCustomer")]
    public async Task<IActionResult> ChangeCustomer(int customerId, SaveCustomerDto dto)
    {
        await _customerService.ChangeCustomer(customerId, dto);
        return NoContent();
    }
}
