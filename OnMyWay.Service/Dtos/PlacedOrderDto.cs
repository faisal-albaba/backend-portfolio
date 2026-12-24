namespace OnMyWay.Service.Dtos;

public class PlacedOrderDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
