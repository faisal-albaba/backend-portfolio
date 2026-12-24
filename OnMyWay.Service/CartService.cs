using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.CartRules;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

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

        var cart = await _context.Carts
            .Include(c => c.Store)
            .Include(c => c.Lines)
                .ThenInclude(cl => cl.Options)
                    .ThenInclude(clo => clo.ProductOption)
            .Include(c => c.Lines)
                .ThenInclude(cl => cl.Product)
                    .ThenInclude(p => p.ProductOptions)
                        .ThenInclude(ppo => ppo.ProductOption)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (cart is null || !cart.Lines.Any())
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

        var lines = cart.Lines.Select(cl =>
        {
            var product = cl.Product;
            var chosenOptions = cl.Options
                .Select(clo => clo.ProductOption)
                .ToList();

            var extraTotal = chosenOptions.Sum(opt =>
                product.ProductOptions.FirstOrDefault(x => x.ProductOptionID == opt.Id)?.Price ?? 0m);

            return new CartLineDto
            {
                CartLineId = cl.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Options = chosenOptions.Select(opt => opt.Name).ToList(),
                Note = cl.Note,
                Quantity = cl.Quantity,
                UnitPrice = product.Price + extraTotal
            };
        }).ToList();

        return new CartDto
        {
            CustomerId = customerId,
            StoreId = cart.Store?.Id,
            StoreName = cart.Store?.Name,
            Lines = lines,
            DeliveryFee = cart.Store?.DeliveryFee ?? 0m
        };
    }

    public async Task AddLine(int customerId, AddCartLineDto dto)
    {
        var customerExists = await _context.Users.AnyAsync(u => u.Id == customerId);
        if (!customerExists)
        {
            throw new NotFoundException($"Customer {customerId} was not found.");
        }

        var product = await _context.Products
            .Include(p => p.StoreSection)
                .ThenInclude(ss => ss.Store)
            .Include(p => p.ProductOptions)
                .ThenInclude(ppo => ppo.ProductOption)
            .Include(p => p.ProductOptionGroups)
                .ThenInclude(pog => pog.OptionGroup)
            .FirstOrDefaultAsync(p => p.Id == dto.ProductId);

        if (product is null)
        {
            throw new NotFoundException($"Product {dto.ProductId} was not found.");
        }

        var newLine = new NewCartLineDto
        {
            ProductId = product.Id,
            ProductName = product.Name,
            IsSoldOut = !product.IsAvailable || product.StockQuantity == 0,
            StoreId = product.StoreSection.Store.Id,
            StoreName = product.StoreSection.Store.Name,
            StoreIsPaused = !product.StoreSection.Store.IsWorking,
            OptionGroups = product.ProductOptionGroups.Select(pog => new OptionGroupDto
            {
                Id = pog.OptionGroup.Id,
                Name = pog.OptionGroup.Name,
                MinOptions = pog.MinQty,
                MaxOptions = pog.MaxQty,
                Options = product.ProductOptions
                    .Where(ppo => ppo.OptionGroupID == pog.OptionGroup.Id)
                    .Select(ppo => new ProductOptionDto
                    {
                        Id = ppo.ProductOption.Id,
                        Name = ppo.ProductOption.Name,
                        ExtraPrice = ppo.Price
                    }).ToList()
            }).ToList(),
            ChosenOptionIds = dto.OptionIds,
            Quantity = dto.Quantity,
            StockQuantity = product.StockQuantity,
            CartStoreId = null
        };

        var cart = await _context.Carts
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (cart is not null)
        {
            var cartHasLines = await _context.CartLines.AnyAsync(cl => cl.CartId == cart.Id);
            if (cartHasLines)
            {
                newLine.CartStoreId = cart.StoreId;
            }
        }

        // Run all rules before saving anything
        foreach (var rule in _rules)
        {
            rule.Check(newLine);
        }

        if (cart is null)
        {
            cart = new Cart
            {
                CustomerId = customerId
            };
            _context.Carts.Add(cart);
        }

        cart.StoreId = newLine.StoreId;

        var cartLine = new CartLine
        {
            Cart = cart,
            ProductId = product.Id,
            Quantity = dto.Quantity,
            Note = dto.Note
        };

        foreach (var optionId in dto.OptionIds)
        {
            cartLine.Options.Add(new CartLineOption
            {
                ProductOptionId = optionId
            });
        }

        _context.CartLines.Add(cartLine);
        await _context.SaveChangesAsync();
    }

    public async Task ChangeQuantity(int cartLineId, ChangeCartLineDto dto)
    {
        var cartLine = await _context.CartLines
            .FirstOrDefaultAsync(cl => cl.Id == cartLineId);

        if (cartLine is null)
        {
            throw new NotFoundException($"Cart line {cartLineId} was not found.");
        }

        cartLine.Quantity = dto.Quantity;
        await _context.SaveChangesAsync();
    }

    public async Task RemoveLine(int cartLineId)
    {
        var cartLine = await _context.CartLines
            .Include(cl => cl.Cart)
            .Include(cl => cl.Options)
            .FirstOrDefaultAsync(cl => cl.Id == cartLineId);

        if (cartLine is null)
        {
            throw new NotFoundException($"Cart line {cartLineId} was not found.");
        }

        _context.CartLineOptions.RemoveRange(cartLine.Options);
        _context.CartLines.Remove(cartLine);

        var hasOtherLines = await _context.CartLines
            .AnyAsync(cl => cl.CartId == cartLine.CartId && cl.Id != cartLineId);
        if (!hasOtherLines)
        {
            cartLine.Cart.StoreId = null;
        }

        await _context.SaveChangesAsync();
    }

    public async Task EmptyCart(int customerId)
    {
        var cart = await _context.Carts
            .Include(c => c.Lines)
                .ThenInclude(cl => cl.Options)
            .FirstOrDefaultAsync(c => c.CustomerId == customerId);

        if (cart is null || !cart.Lines.Any())
        {
            throw new NotFoundException($"Cart for customer {customerId} was not found.");
        }

        foreach (var line in cart.Lines)
        {
            _context.CartLineOptions.RemoveRange(line.Options);
        }
        _context.CartLines.RemoveRange(cart.Lines);
        cart.StoreId = null;

        await _context.SaveChangesAsync();
    }
}
