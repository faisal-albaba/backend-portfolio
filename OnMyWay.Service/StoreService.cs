using Microsoft.EntityFrameworkCore;
using OnMyWay.Data;
using OnMyWay.Data.Entities;

namespace OnMyWay.Service;

public class StoreService : IStoreService
{
    private readonly AppDbContext _context;

    public StoreService(AppDbContext context)
    {
        _context = context;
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
}
