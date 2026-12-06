using System;
using System.Net.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;
using OnMyWay.Service.Options;

namespace OnMyWay.Service;

public class StoreService : IStoreService
{
    private readonly AppDbContext _context;
    private readonly IRouteClient _routeClient;
    private readonly ILogger<StoreService> _logger;
    private readonly RouteServiceOptions _routeOptions;

    public StoreService(AppDbContext context, IRouteClient routeClient, ILogger<StoreService> logger, IOptions<RouteServiceOptions> routeOptions)
    {
        _context = context;
        _routeClient = routeClient;
        _logger = logger;
        _routeOptions = routeOptions.Value;
    }

    public Task<List<StoreDto>> GetStores()
    {
        return _context.Stores
            .Select(s => new StoreDto(s.Id, s.Name, s.StoreType.TypeName, s.IsWorking))
            .ToListAsync();
    }

    public Task<List<MenuItemDto>> GetMenu(int storeId)
    {
        return _context.Products
            .Where(p => p.StoreID == storeId && !p.IsDeleted)
            .Select(p => new MenuItemDto(
                p.Id,
                p.Name,
                p.Price,
                p.StoreSection.Section.Name,
                p.IsAvailable
            ))
            .ToListAsync();
    }

    public async Task<StoreRouteDto> GetRoute(int storeId, int addressId)
    {
        var store = await _context.Stores
            .Include(s => s.Coordinates)
            .FirstOrDefaultAsync(s => s.Id == storeId);
        if (store is null)
        {
            throw new NotFoundException($"Store {storeId} was not found.");
        }

        var address = await _context.UserLocations
            .Include(u => u.Coordinates)
            .FirstOrDefaultAsync(u => u.Id == addressId);
        if (address is null)
        {
            throw new NotFoundException($"Address {addressId} was not found.");
        }

        try
        {
            var response = await _routeClient.GetRoute(
                new PinDto { Latitude = (double)store.Coordinates.Latitude, Longitude = (double)store.Coordinates.Longitude },
                new PinDto { Latitude = (double)address.Coordinates.Latitude, Longitude = (double)address.Coordinates.Longitude });

            if (response is null || response.Routes is null || response.Routes.Count == 0)
            {
                throw new NotFoundException($"No route found between store {storeId} and address {addressId}.");
            }

            var route = response.Routes[0];
            return new StoreRouteDto
            {
                StoreId = storeId,
                AddressId = addressId,
                DistanceKm = Math.Round((decimal)route.Distance / 1000m, 1),
                DurationMinutes = (int)Math.Round(route.Duration / 60.0),
                IsEstimate = false
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "OSRM request failed for store {StoreId} to address {AddressId}: {Message}", storeId, addressId, ex.Message);
            return EstimateRoute(storeId, addressId, store, address);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "OSRM request timed out for store {StoreId} to address {AddressId}: {Message}", storeId, addressId, ex.Message);
            return EstimateRoute(storeId, addressId, store, address);
        }
    }

    private StoreRouteDto EstimateRoute(int storeId, int addressId, Store store, UserLocation address)
    {
        const double earthRadiusKm = 6371.0;

        var lat1 = (double)store.Coordinates.Latitude * Math.PI / 180.0;
        var lat2 = (double)address.Coordinates.Latitude * Math.PI / 180.0;
        var dLat = ((double)address.Coordinates.Latitude - (double)store.Coordinates.Latitude) * Math.PI / 180.0;
        var dLon = ((double)address.Coordinates.Longitude - (double)store.Coordinates.Longitude) * Math.PI / 180.0;

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(lat1) * Math.Cos(lat2) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        var distanceKm = earthRadiusKm * c;
        var durationMinutes = distanceKm / _routeOptions.EstimateSpeedKmPerHour * 60.0;

        _logger.LogWarning("Returning estimated route (straight-line haversine) for store {StoreId} to address {AddressId}: {DistanceKm:F1} km, {DurationMinutes:F0} minutes", storeId, addressId, distanceKm, durationMinutes);

        return new StoreRouteDto
        {
            StoreId = storeId,
            AddressId = addressId,
            DistanceKm = Math.Round((decimal)distanceKm, 1),
            DurationMinutes = (int)Math.Round(durationMinutes),
            IsEstimate = true
        };
    }
}
