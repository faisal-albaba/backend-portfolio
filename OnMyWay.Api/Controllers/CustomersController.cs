using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomersController : ControllerBase
{
    private readonly IAddressService _addressService;
    private readonly ICustomerService _customerService;
    private readonly AppDbContext _context;

    public CustomersController(IAddressService addressService, ICustomerService customerService, AppDbContext context)
    {
        _addressService = addressService;
        _customerService = customerService;
        _context = context;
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
        var coordinates = new Coordinates
        {
            Longitude = address.Longitude,
            Latitude = address.Latitude,
            IsDeleted = false
        };
        _context.Coordinates.Add(coordinates);
        await _context.SaveChangesAsync();

        var dto = new AddressDto(
            address.Name,
            address.City,
            address.Area,
            address.Street,
            int.TryParse(address.BuildingNo, out var bn) ? bn : 0,
            int.TryParse(address.Floor, out var fl) ? fl : 0,
            address.Notes,
            coordinates.Id
        );
        return await _addressService.AddAddress(userId, dto);
    }

    [HttpPut("addresses/{id}")]
    public async Task ChangeAddress([FromRoute] int id, SaveAddressDto address)
    {
        var existing = _context.UserLocations.Find(id);
        if (existing is null)
            throw new NotFoundException($"Address {id} was not found.");

        var coordinates = await _context.Coordinates.FindAsync(existing.CoordinatesID);
        if (coordinates is not null)
        {
            coordinates.Longitude = address.Longitude;
            coordinates.Latitude = address.Latitude;
        }
        else
        {
            coordinates = new Coordinates
            {
                Longitude = address.Longitude,
                Latitude = address.Latitude,
                IsDeleted = false
            };
            _context.Coordinates.Add(coordinates);
            existing.CoordinatesID = coordinates.Id;
        }

        var dto = new AddressDto(
            address.Name,
            address.City,
            address.Area,
            address.Street,
            int.TryParse(address.BuildingNo, out var bn) ? bn : 0,
            int.TryParse(address.Floor, out var fl) ? fl : 0,
            address.Notes,
            existing.CoordinatesID
        );
        await _addressService.ChangeAddress(id, dto);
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
