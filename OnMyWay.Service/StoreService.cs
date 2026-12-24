using System;
using System.Net.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Data.Enums;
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
        var nowAmman = DateTime.UtcNow + TimeSpan.FromHours(3);
        var today = (enDayOfWeek)((int)nowAmman.DayOfWeek + 1);

        return _context.Stores
            .Select(s => new StoreDto
            {
                Id = s.Id,
                Name = s.Name,
                TypeName = s.StoreType.TypeName,
                IsWorking = s.IsWorking,
                OpensAt = s.WorkingHours
                    .Where(wh => wh.DayOfWeek == today && !wh.IsDeleted)
                    .Select(wh => (TimeOnly?)wh.OpensAt)
                    .FirstOrDefault() ?? new TimeOnly(0, 0),
                ClosesAt = s.WorkingHours
                    .Where(wh => wh.DayOfWeek == today && !wh.IsDeleted)
                    .Select(wh => (TimeOnly?)wh.ClosesAt)
                    .FirstOrDefault() ?? new TimeOnly(0, 0),
                DeliveryFee = s.DeliveryFee
            })
            .ToListAsync();
    }

    public async Task<PagedResultDto<StoreDto>> SearchStores(string? name, int page, int pageSize)
    {
        var nowAmman = DateTime.UtcNow + TimeSpan.FromHours(3);
        var today = (enDayOfWeek)((int)nowAmman.DayOfWeek + 1);

        var query = _context.Stores.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(s => s.Name.Contains(name));
        }

        var totalCount = await query.CountAsync();

        var stores = await query
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StoreDto
            {
                Id = s.Id,
                Name = s.Name,
                TypeName = s.StoreType.TypeName,
                IsWorking = s.IsWorking,
                OpensAt = s.WorkingHours
                    .Where(wh => wh.DayOfWeek == today && !wh.IsDeleted)
                    .Select(wh => (TimeOnly?)wh.OpensAt)
                    .FirstOrDefault() ?? new TimeOnly(0, 0),
                ClosesAt = s.WorkingHours
                    .Where(wh => wh.DayOfWeek == today && !wh.IsDeleted)
                    .Select(wh => (TimeOnly?)wh.ClosesAt)
                    .FirstOrDefault() ?? new TimeOnly(0, 0),
                DeliveryFee = s.DeliveryFee
            })
            .ToListAsync();

        return new PagedResultDto<StoreDto>
        {
            Items = stores,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StoreDetailsDto> GetStoreDetails(int storeId)
    {
        var store = await _context.Stores
            .Include(s => s.StoreType)
            .Include(s => s.WorkingHours)
            .FirstOrDefaultAsync(s => s.Id == storeId && !s.IsDeleted);

        if (store is null)
        {
            throw new NotFoundException($"Store {storeId} was not found.");
        }

        var nowAmman = DateTime.UtcNow + TimeSpan.FromHours(3);
        var today = (enDayOfWeek)((int)nowAmman.DayOfWeek + 1);
        var workingHours = store.WorkingHours
            .Where(wh => wh.DayOfWeek == today && !wh.IsDeleted)
            .FirstOrDefault();

        var productCount = await _context.Products
            .CountAsync(p => p.StoreSection.StoreID == storeId);

        return new StoreDetailsDto
        {
            Id = store.Id,
            Name = store.Name,
            Type = store.StoreType.TypeName,
            OpensAt = workingHours is not null ? workingHours.OpensAt : new TimeOnly(0, 0),
            ClosesAt = workingHours is not null ? workingHours.ClosesAt : new TimeOnly(0, 0),
            IsPaused = !store.IsWorking,
            DeliveryFee = store.DeliveryFee,
            ProductCount = productCount
        };
    }

    public async Task<StoreDashboardDto> GetDashboard(int storeId)
    {
        var storeExists = await _context.Stores.AnyAsync(s => s.Id == storeId);
        if (!storeExists)
        {
            throw new NotFoundException($"Store {storeId} was not found.");
        }

        var nowUtc = DateTime.UtcNow;
        var ammanOffset = TimeSpan.FromHours(3);
        var nowAmman = nowUtc + ammanOffset;
        var todayStartAmman = new DateTime(nowAmman.Year, nowAmman.Month, nowAmman.Day);
        var todayStartUtc = todayStartAmman - ammanOffset;
        var todayEndUtc = todayStartAmman.AddDays(1) - ammanOffset;
        var thirtyDaysStartUtc = todayStartAmman.AddDays(-29) - ammanOffset;

        // Query 1: today's count & revenue, and last-30-days average (one scan of the 30-day window)
        var window = await _context.Orders
            .Where(o => o.StoreID == storeId)
            .Where(o => o.OrderPlacedAtUtc >= thirtyDaysStartUtc && o.OrderPlacedAtUtc < todayEndUtc)
            .Where(o => o.OrderStatus != enOrderStatus.Declined && o.OrderStatus != enOrderStatus.Cancelled)
            .GroupBy(o => 1)
            .Select(g => new
            {
                TodayOrderCount = g.Count(o => o.OrderPlacedAtUtc >= todayStartUtc),
                TodayRevenue = g.Sum(o => o.OrderPlacedAtUtc >= todayStartUtc ? o.Total : 0m),
                AverageOrderValue = g.Average(o => o.Total)
            })
            .FirstOrDefaultAsync();

        var todayOrderCount = window?.TodayOrderCount ?? 0;
        var todayRevenue = window?.TodayRevenue ?? 0m;
        var averageOrderValue = window?.AverageOrderValue ?? 0m;

        // Query 2: top 5 products by quantity sold in the last 30 days
        var topProducts = await _context.OrderLines
            .Where(ol => ol.Order.StoreID == storeId)
            .Where(ol => ol.Order.OrderPlacedAtUtc >= thirtyDaysStartUtc && ol.Order.OrderPlacedAtUtc < todayEndUtc)
            .Where(ol => ol.Order.OrderStatus != enOrderStatus.Declined && ol.Order.OrderStatus != enOrderStatus.Cancelled)
            .GroupBy(ol => ol.ProductName)
            .Select(g => new TopProductDto
            {
                ProductName = g.Key,
                Quantity = g.Sum(ol => ol.Quantity)
            })
            .OrderByDescending(p => p.Quantity)
            .Take(5)
            .ToListAsync();

        // Query 3: active orders count per active status
        var activeByStatus = await _context.Orders
            .Where(o => o.StoreID == storeId)
            .Where(o => o.OrderStatus == enOrderStatus.Pending
                     || o.OrderStatus == enOrderStatus.Accepted
                     || o.OrderStatus == enOrderStatus.Preparing
                     || o.OrderStatus == enOrderStatus.OutForDelivery)
            .GroupBy(o => o.OrderStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var activeOrders = activeByStatus
            .ToDictionary(x => x.Status.ToString(), x => x.Count);

        return new StoreDashboardDto
        {
            TodayOrderCount = todayOrderCount,
            TodayRevenue = todayRevenue,
            AverageOrderValue = averageOrderValue,
            TopProducts = topProducts,
            ActiveOrders = activeOrders
        };
    }

    public async Task<StoreMenuDto> GetMenu(int storeId)
    {
        var menu = await _context.Stores
            .Where(s => s.Id == storeId)
            .Select(s => new StoreMenuDto
            {
                StoreId = s.Id,
                StoreName = s.Name,
                Sections = s.StoreSections
                    .OrderBy(ss => ss.DisplayOrder)
                    .ThenBy(ss => ss.Id)
                    .Select(ss => new MenuSectionDto
                    {
                        Name = ss.Section.Name,
                        Products = ss.Products
                            .OrderBy(p => p.Id)
                            .Select(p => new ProductDto
                            {
                                Id = p.Id,
                                Name = p.Name,
                                Price = p.Price,
                                IsSoldOut = !p.IsAvailable || p.StockQuantity == 0,
                                StockQuantity = p.StockQuantity,
                                OptionGroups = p.ProductOptionGroups
                                    .OrderBy(pog => pog.Id)
                                    .Select(pog => new OptionGroupDto
                                    {
                                        Id = pog.OptionGroup.Id,
                                        Name = pog.OptionGroup.Name,
                                        MinOptions = pog.MinQty,
                                        MaxOptions = pog.MaxQty,
                                        Options = p.ProductOptions
                                            .Where(ppo => ppo.OptionGroupID == pog.OptionGroupID)
                                            .OrderBy(ppo => ppo.Id)
                                            .Select(ppo => new ProductOptionDto
                                            {
                                                Id = ppo.ProductOption.Id,
                                                Name = ppo.ProductOption.Name,
                                                ExtraPrice = ppo.Price
                                            })
                                            .ToList()
                                    })
                                    .ToList()
                            })
                            .ToList()
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (menu is null)
            throw new NotFoundException($"Store {storeId} was not found.");

        return menu;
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
