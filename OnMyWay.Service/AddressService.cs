using System;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.Dtos;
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
            .Select(u => new AddressDto
            {
                Id = u.Id,
                LocationName = u.LocationName,
                City = u.City,
                Area = u.Area,
                Street = u.Street,
                BuildingNO = u.BuildingNO,
                Floor = u.Floor,
                Notes = u.Notes,
                CoordinatesID = u.CoordinatesID,
                Latitude = u.Coordinates.Latitude,
                Longitude = u.Coordinates.Longitude
            })
            .ToListAsync();
    }

    public async Task<AddressDto> GetAddress(int id)
    {
        var address = await _context.UserLocations
            .Where(u => u.Id == id && !u.IsDeleted)
            .Select(u => new AddressDto
            {
                Id = u.Id,
                LocationName = u.LocationName,
                City = u.City,
                Area = u.Area,
                Street = u.Street,
                BuildingNO = u.BuildingNO,
                Floor = u.Floor,
                Notes = u.Notes,
                CoordinatesID = u.CoordinatesID,
                Latitude = u.Coordinates.Latitude,
                Longitude = u.Coordinates.Longitude
            })
            .FirstOrDefaultAsync();

        if (address is null)
            throw new NotFoundException($"Address {id} was not found.");

        return address;
    }

    public async Task<int> AddAddress(int userId, SaveAddressDto address)
    {
        var customerExists = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Id == userId);
        if (!customerExists)
            throw new NotFoundException($"Customer {userId} was not found.");

        var coordinates = new Coordinates
        {
            Longitude = address.Longitude,
            Latitude = address.Latitude
        };
        _context.Coordinates.Add(coordinates);

        var entity = new UserLocation
        {
            LocationName = address.Name,
            City = address.City,
            Area = address.Area,
            Street = address.Street,
            BuildingNO = address.BuildingNo,
            Floor = address.Floor ?? string.Empty,
            Notes = address.Notes,
            Coordinates = coordinates,
            UserID = userId
        };

        _context.UserLocations.Add(entity);
        await _context.SaveChangesAsync();

        return entity.Id;
    }

    public async Task ChangeAddress(int id, SaveAddressDto address)
    {
        var entity = await _context.UserLocations
            .Include(u => u.Coordinates)
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        if (entity is null)
        {
            throw new NotFoundException($"Address {id} was not found.");
        }

        entity.LocationName = address.Name;
        entity.City = address.City;
        entity.Area = address.Area;
        entity.Street = address.Street;
        entity.BuildingNO = address.BuildingNo;
        entity.Floor = address.Floor ?? string.Empty;
        entity.Notes = address.Notes;

        if (entity.Coordinates is not null)
        {
            entity.Coordinates.Longitude = address.Longitude;
            entity.Coordinates.Latitude = address.Latitude;
        }
        else
        {
            entity.Coordinates = new Coordinates
            {
                Longitude = address.Longitude,
                Latitude = address.Latitude
            };
        }

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAddress(int id)
    {
        var entity = await _context.UserLocations.FindAsync(id);
        if (entity is null)
        {
            throw new NotFoundException($"Address {id} was not found.");
        }

        _context.UserLocations.Remove(entity);

        await _context.SaveChangesAsync();
    }
}
