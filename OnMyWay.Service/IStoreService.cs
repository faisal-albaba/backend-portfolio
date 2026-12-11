using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IStoreService
{
    Task<List<StoreDto>> GetStores();
    Task<PagedResultDto<StoreDto>> SearchStores(string? name, int page, int pageSize);
    Task<StoreDetailsDto> GetStoreDetails(int storeId);
    Task<StoreDashboardDto> GetDashboard(int storeId);
    Task<List<MenuItemDto>> GetMenu(int storeId);
    Task<StoreRouteDto> GetRoute(int storeId, int addressId);
}

public record StoreDto(int Id, string Name, string TypeName, bool IsWorking);

public record MenuItemDto(int Id, string Name, decimal Price, string Section, bool IsAvailable);


