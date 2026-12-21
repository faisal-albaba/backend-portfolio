namespace OnMyWay.Service.Dtos;

public class OrderDetailsDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public decimal ItemsTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public AddressDto DeliveryAddress { get; set; } = null!;
    public string? DriverName { get; set; }
    public List<OrderLineDto> Lines { get; set; } = new List<OrderLineDto>();
    public List<OrderStatusChangeDto> StatusHistory { get; set; } = new List<OrderStatusChangeDto>();
}
