using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IProductService
{
    Task<PagedResultDto<ProductSearchItemDto>> SearchProducts(
        int? storeId,
        string? text,
        decimal? minPrice,
        decimal? maxPrice,
        bool? inStockOnly,
        string? sortBy,
        bool? descending,
        int page,
        int pageSize);
}
