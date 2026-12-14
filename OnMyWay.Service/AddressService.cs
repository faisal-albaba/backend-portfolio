using System;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service;

public class AddressService : IAddressService
{
    private readonly AppDbContext _context;

    public AddressService(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<AddressDto>> GetCustomerAddresses(int userId)
    {
        return _context.UserLocations
            .Where(u => u.UserID == userId && !u.IsDeleted)
            .Select(u => new AddressDto(
                u.LocationName,
                u.City,
                u.Area,
                u.Street,
                u.BuildingNO,
                u.Floor,
                u.Notes,
                u.CoordinatesID
            ))
            .ToListAsync();
    }

    public async Task<AddressDto> GetAddress(int id)
    {
        var address = await _context.UserLocations
            .Where(u => u.Id == id && !u.IsDeleted)
            .Select(u => new AddressDto(
                u.LocationName,
                u.City,
                u.Area,
                u.Street,
                u.BuildingNO,
                u.Floor,
                u.Notes,
                u.CoordinatesID
            ))
            .FirstOrDefaultAsync();

        if (address is null)
            throw new NotFoundException($"Address {id} was not found.");

        return address;
    }

    public Task<int> AddAddress(int userId, AddressDto address)
    {
        var entity = new UserLocation
        {
            LocationName = address.LocationName,
            City = address.City,
            Area = address.Area,
            Street = address.Street,
            BuildingNO = address.BuildingNO,
            Floor = address.Floor,
            Notes = address.Notes,
            CoordinatesID = address.CoordinatesID,
            UserID = userId,
            IsDeleted = false
        };

        _context.UserLocations.Add(entity);
        return _context.SaveChangesAsync();
    }

    public Task ChangeAddress(int id, AddressDto address)
    {
        var entity = _context.UserLocations.Find(id);
        if (entity is null)
        {
            throw new NotFoundException($"Address {id} was not found.");
        }

        entity.LocationName = address.LocationName;
        entity.City = address.City;
        entity.Area = address.Area;
        entity.Street = address.Street;
        entity.BuildingNO = address.BuildingNO;
        entity.Floor = address.Floor;
        entity.Notes = address.Notes;
        entity.CoordinatesID = address.CoordinatesID;

        return _context.SaveChangesAsync();
    }

    public Task DeleteAddress(int id)
    {
        var entity = _context.UserLocations.Find(id);
        if (entity is null)
        {
            throw new NotFoundException($"Address {id} was not found.");
        }

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;

        return _context.SaveChangesAsync();
    }
}
