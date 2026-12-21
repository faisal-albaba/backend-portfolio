using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Exceptions;

namespace OnMyWay.Service;

public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResultDto<ProductSearchItemDto>> SearchProducts(
        int? storeId,
        string? text,
        decimal? minPrice,
        decimal? maxPrice,
        bool? inStockOnly,
        string? sortBy,
        bool? descending,
        int page,
        int pageSize)
    {
        var validSortBy = new[] { "name", "price" };
        if (string.IsNullOrWhiteSpace(sortBy) || !validSortBy.Contains(sortBy.ToLowerInvariant()))
        {
            throw new BusinessRuleException($"Invalid sortBy value '{sortBy}'. Allowed values: name, price.");
        }

        var isDescending = descending ?? false;

        var query = _context.Products
            .Include(p => p.StoreSection)
                .ThenInclude(ss => ss.Store)
            .Include(p => p.StoreSection)
                .ThenInclude(ss => ss.Section)
            .AsQueryable();

        if (storeId.HasValue)
        {
            query = query.Where(p => p.StoreSection.StoreID == storeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            query = query.Where(p => p.Name.Contains(text));
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        if (inStockOnly == true)
        {
            query = query.Where(p => p.IsAvailable && p.StockQuantity > 0);
        }

        var totalCount = await query.CountAsync();

        var ordered = sortBy.ToLowerInvariant() switch
        {
            "name" => isDescending
                ? query.OrderByDescending(p => p.Name).ThenByDescending(p => p.Id)
                : query.OrderBy(p => p.Name).ThenBy(p => p.Id),
            "price" => isDescending
                ? query.OrderByDescending(p => p.Price).ThenByDescending(p => p.Id)
                : query.OrderBy(p => p.Price).ThenBy(p => p.Id),
            _ => query.OrderBy(p => p.Id)
        };

        var products = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductSearchItemDto
            {
                ProductId = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                IsSoldOut = !p.IsAvailable || p.StockQuantity == 0,
                StoreId = p.StoreSection.StoreID,
                StoreName = p.StoreSection.Store.Name,
                MenuSectionName = p.StoreSection.Section.Name
            })
            .ToListAsync();

        return new PagedResultDto<ProductSearchItemDto>
        {
            Items = products,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
}
