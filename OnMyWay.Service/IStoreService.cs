using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IStoreService
{
    Task<List<StoreDto>> GetStores();
    Task<PagedResultDto<StoreDto>> SearchStores(string? name, int page, int pageSize);
    Task<StoreDetailsDto> GetStoreDetails(int storeId);
    Task<StoreDashboardDto> GetDashboard(int storeId);
    Task<StoreMenuDto> GetMenu(int storeId);
    Task<StoreRouteDto> GetRoute(int storeId, int addressId);
}


