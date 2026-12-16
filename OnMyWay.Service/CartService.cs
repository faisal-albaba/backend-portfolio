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
using OnMyWay.Service.CartRules;

namespace OnMyWay.Service;

public class CartService : ICartService
{
    private readonly AppDbContext _context;
    private readonly IEnumerable<ICartLineRule> _rules;

    public CartService(AppDbContext context, IEnumerable<ICartLineRule> rules)
    {
        _context = context;
        _rules = rules;
    }

    public async Task<CartDto> GetCart(int customerId)
    {
        var customerExists = await _context.Users
            .IgnoreQueryFilters()
            .AnyAsync(u => u.Id == customerId);
        if (!customerExists)
            throw new NotFoundException($"Customer {customerId} was not found.");

        var cart = await _context.Orders
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.OrderProductOptions)
                    .ThenInclude(opo => opo.ProductOption)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
                    .ThenInclude(p => p.StoreSection)
                        .ThenInclude(ss => ss.Store)
            .Include(o => o.OrderLines)
                .ThenInclude(ol => ol.Product)
                    .ThenInclude(p => p.ProductOptions)
                        .ThenInclude(ppo => ppo.ProductOption)
            .FirstOrDefaultAsync(o => o.UserID == customerId && o.IsCart && !o.IsDeleted);

        if (cart is null)
        {
            return new CartDto
            {
                CustomerId = customerId,
                StoreId = null,
                StoreName = null,
                Lines = new List<CartLineDto>(),
                DeliveryFee = 0
            };
        }

        var store = cart.OrderLines
            .Select(ol => ol.Product.StoreSection.Store)
            .FirstOrDefault();

        var lines = cart.OrderLines.Where(ol => !ol.IsDeleted).Select(ol =>
        {
            var product = ol.Product;
            var optionPrices = ol.OrderProductOptions
                .Where(opo => !opo.IsDeleted)
                .Select(opo => opo.ProductOption)
                .ToList();

            var options = optionPrices.Select(opo =>
            {
                var ppo = product.ProductOptions
                    .FirstOrDefault(x => x.ProductOptionID == opo.Id);
                return new { Option = opo, ExtraPrice = ppo?.Price ?? 0m };
            }).ToList();

            var unitPrice = product.Price + options.Sum(o => o.ExtraPrice);

            return new CartLineDto
            {
                CartLineId = ol.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Options = optionPrices.Select(opo => opo.Name).ToList(),
                Note = ol.Notes,
                Quantity = ol.Quantity,
                UnitPrice = unitPrice
            };
        }).ToList();

        return new CartDto
        {
            CustomerId = customerId,
            StoreId = store?.Id,
            StoreName = store?.Name,
            Lines = lines,
            DeliveryFee = store?.DeliveryFee ?? 0m
        };
    }

    public async Task AddLine(int customerId, AddCartLineDto dto)
    {
        var product = await _context.Products
            .Include(p => p.StoreSection)
                .ThenInclude(ss => ss.Store)
            .Include(p => p.ProductOptions)
                .ThenInclude(ppo => ppo.ProductOption)
            .Include(p => p.ProductOptionGroups)
                .ThenInclude(pog => pog.OptionGroup)
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId && !p.IsDeleted);

        if (product is null)
        {
            throw new NotFoundException($"Product {dto.ProductId} was not found.");
        }

        if (!product.IsAvailable || product.StockQuantity == 0)
        {
            throw new BusinessRuleException($"{product.Name} is sold out.");
        }

        // Validate option IDs belong to this product
        var validOptionIds = product.ProductOptions
            .Select(ppo => ppo.ProductOptionID)
            .ToHashSet();

        foreach (var optionId in dto.OptionIds)
        {
            if (!validOptionIds.Contains(optionId))
            {
                throw new BusinessRuleException($"Option {optionId} is not an option of {product.Name}.");
            }
        }

        // Build NewCartLineDto for rules — real groups, each with only its own options
        var productOptionGroups = product.ProductOptionGroups
            .Where(pog => !pog.IsDeleted)
            .ToList();

        var newLine = new NewCartLineDto
        {
            ProductId = product.Id,
            ProductName = product.Name,
            IsSoldOut = !product.IsAvailable || product.StockQuantity == 0,
            StoreId = product.StoreSection.Store.Id,
            StoreName = product.StoreSection.Store.Name,
            StoreIsPaused = !product.StoreSection.Store.IsWorking,
            OptionGroups = productOptionGroups.Select(pog => new OptionGroupDto
            {
                Id = pog.OptionGroup.Id,
                Name = pog.OptionGroup.Name,
                MinQty = pog.MinQty,
                MaxQty = pog.MaxQty,
                Options = product.ProductOptions
                    .Where(ppo => ppo.OptionGroupID == pog.OptionGroup.Id)
                    .Select(ppo => new ProductOptionDto
                    {
                        Id = ppo.ProductOption.Id,
                        Name = ppo.ProductOption.Name,
                        Price = ppo.Price
                    }).ToList()
            }).ToList(),
            ChosenOptionIds = dto.OptionIds,
            Quantity = dto.Quantity,
            StockQuantity = product.StockQuantity,
            CartStoreId = null // will be set below if cart already exists
        };

        // Find or create cart
        var cart = await _context.Orders
            .FirstOrDefaultAsync(o => o.UserID == customerId && o.IsCart && !o.IsDeleted);

        var cartHasLines = false;
        if (cart is not null)
        {
            cartHasLines = await _context.OrderLines.AnyAsync(ol => ol.OrderID == cart.Id);
        }

        if (cartHasLines)
        {
            newLine.CartStoreId = cart.StoreID;
        }

        // Run all rules before saving anything
        foreach (var rule in _rules)
        {
            rule.Check(newLine);
        }

        if (cart is null)
        {
            cart = new Order
            {
                UserID = customerId,
                StoreID = newLine.StoreId,
                IsCart = true,
                IsDeleted = false,
                PaymentMethod = enPaymentMethod.Cash,
                OrderStatus = enOrderStatus.Pending,
                OrderPlacedAt = null,
                DriverID = null,
                LocationID = null,
                OrderCode = Guid.NewGuid().ToString("N")[..12],
                ItemsTotal = 0,
                Total = 0
            };
            _context.Orders.Add(cart);
        }

        var orderLine = new OrderLine
        {
            Order = cart,
            ProductID = product.Id,
            Quantity = dto.Quantity,
            PriceSnapshot = product.Price,
            Notes = dto.Note,
            IsDeleted = false
        };
        _context.OrderLines.Add(orderLine);
        await _context.SaveChangesAsync(); // get order line ID

        // Add order product options
        foreach (var optionId in dto.OptionIds)
        {
            var ppo = product.ProductOptions
                .FirstOrDefault(x => x.ProductOptionID == optionId);
            var orderProductOption = new OrderProductOption
            {
                OrderLineID = orderLine.Id,
                ProductOptionID = optionId,
                PriceSnapshot = ppo?.Price ?? 0m,
                IsDeleted = false
            };
            _context.OrderProductOptions.Add(orderProductOption);
        }

        await _context.SaveChangesAsync();
    }

    public async Task ChangeQuantity(int cartLineId, ChangeCartLineDto dto)
    {
        var orderLine = await _context.OrderLines
            .Include(ol => ol.Order)
            .FirstOrDefaultAsync(ol => ol.Id == cartLineId && ol.Order.IsCart && !ol.IsDeleted);

        if (orderLine is null)
        {
            throw new NotFoundException($"Order line {cartLineId} was not found.");
        }

        orderLine.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
    }

    public async Task RemoveLine(int cartLineId)
    {
        var orderLine = await _context.OrderLines
            .Include(ol => ol.Order)
            .Include(ol => ol.OrderProductOptions)
            .FirstOrDefaultAsync(ol => ol.Id == cartLineId && ol.Order.IsCart && !ol.IsDeleted);

        if (orderLine is null)
        {
            throw new NotFoundException($"Order line {cartLineId} was not found.");
        }

        orderLine.IsDeleted = true;
        orderLine.DeletedAtUtc = DateTime.UtcNow;

        // Soft-delete order product options too
        foreach (var opo in orderLine.OrderProductOptions.Where(opo => !opo.IsDeleted))
        {
            opo.IsDeleted = true;
            opo.DeletedAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    public async Task EmptyCart(int customerId)
    {
        var cart = await _context.Orders
            .FirstOrDefaultAsync(o => o.UserID == customerId && o.IsCart && !o.IsDeleted);

        if (cart is null)
        {
            throw new NotFoundException($"Cart for customer {customerId} was not found.");
        }

        var lines = await _context.OrderLines
            .Include(ol => ol.OrderProductOptions)
            .Where(ol => ol.OrderID == cart.Id && !ol.IsDeleted)
            .ToListAsync();

        if (!lines.Any())
        {
            throw new NotFoundException($"Cart for customer {customerId} was not found.");
        }

        foreach (var line in lines)
        {
            line.IsDeleted = true;
            line.DeletedAtUtc = DateTime.UtcNow;

            foreach (var opo in line.OrderProductOptions.Where(opo => !opo.IsDeleted))
            {
                opo.IsDeleted = true;
                opo.DeletedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
    }
}
