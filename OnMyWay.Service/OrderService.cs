using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Data.Enums;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PlacedOrderDto> PlaceOrder(int customerId, PlaceOrderDto dto)
    {
        // 1. Customer exists
        var customer = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == customerId && !u.IsDeleted);
        if (customer is null)
            throw new NotFoundException($"Customer {customerId} was not found.");

        // 2. Address exists and belongs to this customer
        var address = await _context.UserLocations
            .FirstOrDefaultAsync(a => a.Id == dto.DeliveryAddressId && a.UserID == customerId && !a.IsDeleted);
        if (address is null)
            throw new NotFoundException($"Address {dto.DeliveryAddressId} was not found.");

        // 3. Cart exists with at least one line
        var cart = await _context.Carts
            .IgnoreQueryFilters()
            .Include(c => c.Lines)
                .ThenInclude(cl => cl.Product)
            .Include(c => c.Lines)
                .ThenInclude(cl => cl.Options)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId && !c.IsDeleted);

        if (cart is null || !cart.Lines.Any(cl => !cl.IsDeleted) || !cart.StoreId.HasValue)
            throw new BusinessRuleException("Your cart is empty.");

        // 4. Store not paused
        var store = await _context.Stores
            .FirstOrDefaultAsync(s => s.Id == cart.StoreId.Value && !s.IsDeleted);
        if (store is null)
            throw new NotFoundException($"Store {cart.StoreId} was not found.");
        if (!store.IsWorking)
            throw new BusinessRuleException($"Store {store.Name} has paused its orders.");

        // 5. Validate products (use IgnoreQueryFilters to see deleted products)
        var cartLines = cart.Lines.Where(cl => !cl.IsDeleted).ToList();

        var productQuantities = cartLines
            .GroupBy(cl => cl.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(cl => cl.Quantity));

        var products = new Dictionary<int, Product>();
        foreach (var pq in productQuantities)
        {
            var product = await _context.Products
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Id == pq.Key);

            if (product is null || product.IsDeleted)
            {
                throw new BusinessRuleException(product is null
                    ? $"Product {pq.Key} is deleted."
                    : $"Product {product.Name} is deleted.");
            }

            if (!product.IsAvailable || product.StockQuantity == 0)
            {
                throw new BusinessRuleException($"Product {product.Name} is sold out.");
            }

            if (product.StockQuantity < pq.Value)
            {
                throw new BusinessRuleException($"Only {product.StockQuantity} {product.Name} left.");
            }

            products[pq.Key] = product;
        }

        // 6. Compute totals — read current prices from the database.
        var productIds = cartLines.Select(cl => cl.ProductId).Distinct().ToList();

        var optionPriceKeys = cartLines
            .SelectMany(cl => cl.Options.Where(o => !o.IsDeleted),
                (cl, o) => (ProductID: cl.ProductId, ProductOptionID: o.ProductOptionId))
            .Distinct()
            .ToList();

        var allOptionSnapshots = (await _context.ProductAndProductOptions
            .IgnoreQueryFilters()
            .Where(ppo => productIds.Contains(ppo.ProductID))
            .Select(ppo => new
            {
                ppo.ProductID,
                ppo.ProductOptionID,
                ppo.Price,
                OptionName = ppo.ProductOption.Name
            })
            .ToListAsync())
            .Where(ppo => optionPriceKeys.Any(k => k.ProductID == ppo.ProductID && k.ProductOptionID == ppo.ProductOptionID))
            .ToDictionary(ppo => (ppo.ProductID, ppo.ProductOptionID));

        var itemsTotal = cartLines.Sum(cl =>
        {
            var productPrice = products[cl.ProductId].Price;
            var optionsTotal = cl.Options
                .Where(o => !o.IsDeleted)
                .Sum(o => allOptionSnapshots.TryGetValue((cl.ProductId, o.ProductOptionId), out var opt) ? opt.Price : 0m);
            return (productPrice + optionsTotal) * cl.Quantity;
        });

        var deliveryFee = store.DeliveryFee;
        var total = itemsTotal + deliveryFee;

        // 7. Generate OrderCode using counter table
        var placedAtUtc = DateTime.UtcNow;
        var yearMonth = placedAtUtc.ToString("yyMM");

        var counter = await _context.OrderCodeCounters
            .FirstOrDefaultAsync(c => c.YearMonth == yearMonth && !c.IsDeleted);

        if (counter is null)
        {
            counter = new OrderCodeCounter
            {
                YearMonth = yearMonth,
                NextCounter = 0
            };
            _context.OrderCodeCounters.Add(counter);
        }

        var randomMiddle = new Random().Next(10000, 99999).ToString("D5");
        var orderCode = $"{yearMonth}{randomMiddle}{counter.NextCounter:D3}";
        counter.NextCounter = (counter.NextCounter + 1) % 1000;

        // 8. Create order in a transaction — save first to get its generated Id
        Order order;
        using (var transaction = await _context.Database.BeginTransactionAsync())
        {
            try
            {
                order = new Order
                {
                    UserID = customerId,
                    StoreID = store.Id,
                    LocationID = dto.DeliveryAddressId,
                    DriverID = null,
                    OrderPlacedAtUtc = placedAtUtc,
                    OrderStatus = enOrderStatus.Pending,
                    PaymentMethod = dto.PaymentMethod,
                    OrderCode = orderCode,
                    ItemsTotal = itemsTotal,
                    DeliveryFee = deliveryFee,
                    Total = total,
                    Note = dto.Note
                };
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // 9. Create order lines and options, lower stock
                foreach (var line in cartLines)
                {
                    var orderLine = new OrderLine
                    {
                        OrderID = order.Id,
                        ProductID = line.ProductId,
                        ProductName = products[line.ProductId].Name,
                        Quantity = line.Quantity,
                        PriceSnapshot = products[line.ProductId].Price,
                        Notes = line.Note
                    };
                    _context.OrderLines.Add(orderLine);

                    foreach (var clo in line.Options.Where(o => !o.IsDeleted))
                    {
                        allOptionSnapshots.TryGetValue((line.ProductId, clo.ProductOptionId), out var optSnapshot);
                        _context.OrderProductOptions.Add(new OrderProductOption
                        {
                            OrderLine = orderLine,
                            ProductOptionID = clo.ProductOptionId,
                            OptionName = optSnapshot?.OptionName ?? string.Empty,
                            PriceSnapshot = optSnapshot?.Price ?? 0m
                        });
                    }

                    var product = products[line.ProductId];
                    product.StockQuantity -= line.Quantity;
                }

                // 10. Empty cart (soft-delete lines and options, keep cart row with StoreId null)
                foreach (var line in cartLines)
                {
                    _context.CartLineOptions.RemoveRange(line.Options.Where(o => !o.IsDeleted));
                }
                _context.CartLines.RemoveRange(cartLines);
                cart.StoreId = null;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        return new PlacedOrderDto
        {
            OrderId = order.Id,
            OrderCode = order.OrderCode,
            Total = order.Total
        };
    }

    public async Task<OrderDetailsDto> GetOrderDetails(int orderId)
    {
        // IgnoreQueryFilters: old orders may have deleted products, deleted addresses, etc.
        var order = await _context.Orders
            .IgnoreQueryFilters()
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.OrderProductOptions)
                    .ThenInclude(opo => opo.ProductOption)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
            .Include(o => o.Store)
            .Include(o => o.Location)
                .ThenInclude(l => l!.Coordinates)
            .Include(o => o.Driver)
            .Include(o => o.StatusHistory)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            throw new NotFoundException($"Order {orderId} was not found.");

        var deliveryAddress = order.Location is not null
            ? new AddressDto
            {
                Id = order.Location.Id,
                LocationName = order.Location.LocationName,
                City = order.Location.City,
                Area = order.Location.Area,
                Street = order.Location.Street,
                BuildingNO = order.Location.BuildingNO,
                Floor = order.Location.Floor,
                Notes = order.Location.Notes,
                CoordinatesID = order.Location.CoordinatesID,
                Latitude = order.Location.Coordinates.Latitude,
                Longitude = order.Location.Coordinates.Longitude
            }
            : null;

        var lines = order.OrderLines
            .Where(ol => !ol.IsDeleted)
            .Select(ol => new OrderLineDto
            {
                ProductName = ol.ProductName,
                ProductPrice = ol.PriceSnapshot,
                Quantity = ol.Quantity,
                Note = ol.Notes,
                LineTotal = (ol.PriceSnapshot + ol.OrderProductOptions
                    .Where(opo => !opo.IsDeleted)
                    .Sum(opo => opo.PriceSnapshot)) * ol.Quantity,
                Options = ol.OrderProductOptions
                    .Where(opo => !opo.IsDeleted)
                    .Select(opo => new OrderLineOptionDto
                    {
                        OptionName = opo.OptionName,
                        ExtraPrice = opo.PriceSnapshot
                    })
                    .ToList()
            })
            .ToList();

        var statusHistory = order.StatusHistory
            .OrderBy(h => h.ChangedAtUtc)
            .ThenBy(h => h.Id)
            .Select(h => new OrderStatusChangeDto
            {
                OldStatus = h.OldStatus.ToString(),
                NewStatus = h.NewStatus.ToString(),
                ChangedAtUtc = h.ChangedAtUtc,
                Reason = h.Reason
            })
            .ToList();

        return new OrderDetailsDto
        {
            OrderId = order.Id,
            OrderCode = order.OrderCode,
            PlacedAtUtc = order.OrderPlacedAtUtc ?? DateTime.MinValue,
            StoreName = order.Store?.Name ?? string.Empty,
            Note = order.Note,
            ItemsTotal = order.ItemsTotal,
            DeliveryFee = order.DeliveryFee,
            Total = order.Total,
            Status = order.OrderStatus.ToString(),
            PaymentMethod = order.PaymentMethod.ToString(),
            DeliveryAddress = deliveryAddress!,
            DriverName = order.Driver?.Name,
            Lines = lines,
            StatusHistory = statusHistory
        };
    }

    public async Task<PagedResultDto<OrderSummaryDto>> GetOrders(int customerId, int page, int pageSize)
    {
        // Customer exists
        var customer = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == customerId && !u.IsDeleted);
        if (customer is null)
            throw new NotFoundException($"Customer {customerId} was not found.");

        // Query placed orders for this customer (IgnoreQueryFilters: deleted products/addresses must not hide old orders)
        var query = _context.Orders
            .IgnoreQueryFilters()
            .Include(o => o.Store)
            .Include(o => o.OrderLines)
            .Where(o => o.UserID == customerId);

        var totalCount = await query.CountAsync();

        var orders = await query
            .OrderByDescending(o => o.OrderPlacedAtUtc)
            .ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(o => new OrderSummaryDto
            {
                OrderId = o.Id,
                OrderCode = o.OrderCode,
                PlacedAtUtc = o.OrderPlacedAtUtc ?? DateTime.MinValue,
                Status = o.OrderStatus.ToString(),
                StoreName = o.Store.Name,
                LineCount = o.OrderLines.Count(ol => !ol.IsDeleted),
                Total = o.Total
            })
            .ToListAsync();

        return new PagedResultDto<OrderSummaryDto>
        {
            Items = orders,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task ChangeStatus(int orderId, ChangeOrderStatusDto dto)
    {
        Order order;
        using (var transaction = await _context.Database.BeginTransactionAsync())
        {
            try
            {
                // Order must exist
                order = await _context.Orders
                    .IgnoreQueryFilters()
                    .Include(o => o.OrderLines)
                        .ThenInclude(ol => ol.OrderProductOptions)
                    .FirstOrDefaultAsync(o => o.Id == orderId);

                if (order is null)
                    throw new NotFoundException($"Order {orderId} was not found.");

                // Map decides if the move is allowed
                if (!OrderStatusRules.CanTransition(order.OrderStatus, dto.NewStatus))
                {
                    var allowed = OrderStatusRules.AllowedNext(order.OrderStatus);
                    var allowedList = allowed.Any()
                        ? string.Join(" and ", allowed.Select(s => s.ToString()))
                        : "none";
                    throw new BusinessRuleException(
                        $"An order cannot move from {order.OrderStatus} to {dto.NewStatus}. Allowed next: {allowedList}.");
                }

                // Declined or Cancelled needs a Reason
                if ((dto.NewStatus == enOrderStatus.Declined || dto.NewStatus == enOrderStatus.Cancelled)
                    && string.IsNullOrWhiteSpace(dto.Reason))
                {
                    throw new BusinessRuleException($"A reason is required when moving to {dto.NewStatus}.");
                }

                // OutForDelivery needs a DriverId, and the driver must exist
                if (dto.NewStatus == enOrderStatus.OutForDelivery)
                {
                    if (!dto.DriverId.HasValue)
                        throw new BusinessRuleException($"Moving to {enOrderStatus.OutForDelivery} requires a driver.");

                    var driver = await _context.Drivers
                        .FirstOrDefaultAsync(d => d.Id == dto.DriverId.Value && !d.IsDeleted);
                    if (driver is null)
                        throw new NotFoundException($"Driver {dto.DriverId.Value} was not found.");

                    order.DriverID = dto.DriverId.Value;
                }

                // Write one OrderStatusHistory row
                _context.OrderStatusHistories.Add(new OrderStatusHistory
                {
                    CustomerOrderId = order.Id,
                    OldStatus = order.OrderStatus,
                    NewStatus = dto.NewStatus,
                    ChangedAtUtc = DateTime.UtcNow,
                    Reason = dto.Reason
                });

                order.OrderStatus = dto.NewStatus;

                // Declined: stock comes back. Cancelled: nothing comes back.
                if (dto.NewStatus == enOrderStatus.Declined)
                {
                    var productIds = order.OrderLines
                        .Where(ol => !ol.IsDeleted)
                        .Select(ol => ol.ProductID)
                        .Distinct()
                        .ToList();

                    var products = await _context.Products
                        .IgnoreQueryFilters()
                        .Where(p => productIds.Contains(p.Id))
                        .ToDictionaryAsync(p => p.Id);

                    foreach (var line in order.OrderLines.Where(ol => !ol.IsDeleted))
                    {
                        if (products.TryGetValue(line.ProductID, out var product))
                            product.StockQuantity += line.Quantity;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
