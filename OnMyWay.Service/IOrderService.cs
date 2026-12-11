using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IOrderService
{
    Task<PlacedOrderDto> PlaceOrder(int customerId, PlaceOrderDto dto);
    Task<OrderDetailsDto> GetOrderDetails(int orderId);
    Task<PagedResultDto<OrderSummaryDto>> GetOrders(int customerId, int page, int pageSize);
    Task ChangeStatus(int orderId, ChangeOrderStatusDto dto);
}
