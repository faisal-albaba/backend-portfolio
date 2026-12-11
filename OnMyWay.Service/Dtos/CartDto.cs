using System.Linq;

namespace OnMyWay.Service.Dtos;

public class CartDto
{
    public int CustomerId { get; set; }
    public int? StoreId { get; set; }
    public string? StoreName { get; set; }
    public List<CartLineDto> Lines { get; set; } = new List<CartLineDto>();
    public decimal ItemsTotal => Lines.Sum(line => line.LineTotal);
    public decimal DeliveryFee { get; set; }
    public decimal Total => ItemsTotal + DeliveryFee;
}
