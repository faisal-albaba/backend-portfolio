using OnMyWay.Data.Enums;

namespace OnMyWay.Data.Entities;

public class Order
{
    public int Id { get; set; }
    public enPaymentMethod PaymentMethod { get; set; }
    public int StoreID { get; set; }
    public int UserID { get; set; }
    public int? DriverID { get; set; }
    public int? LocationID { get; set; }
    public DateTime? OrderPlacedAt { get; set; }
    public enOrderStatus OrderStatus { get; set; }
    public bool IsCart { get; set; }

    public Store Store { get; set; } = null!;
    public User User { get; set; } = null!;
    public Driver? Driver { get; set; }
    public UserLocation? Location { get; set; }
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = new List<OrderStatusHistory>();
}