using OnMyWay.Data.Enums;

namespace OnMyWay.Data.Entities;

public class OrderStatusHistory : BaseEntity
{
    public DateTime ChangedAtUtc { get; set; }
    public string? Reason { get; set; }
    public int CustomerOrderId { get; set; }
    public enOrderStatus OldStatus { get; set; }
    public enOrderStatus NewStatus { get; set; }

    public Order Order { get; set; } = null!;
}
