using OnMyWay.Data.Enums;

namespace OnMyWay.Data.Entities;

public class OrderStatusHistory
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime Time { get; set; }
    public string? Notes { get; set; }
    public int OrderID { get; set; }
    public enOrderStatusHistoryStatus OldStatus { get; set; }
    public enOrderStatusHistoryStatus NewStatus { get; set; }

    public Order Order { get; set; } = null!;
}