namespace OnMyWay.Data.Entities;

public class OrderLine : BaseEntity
{
    public int ProductID { get; set; }
    public decimal PriceSnapshot { get; set; }
    public int OrderID { get; set; }
    public int Quantity { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Notes { get; set; }

    public Product Product { get; set; } = null!;
    public Order Order { get; set; } = null!;
    public ICollection<OrderProductOption> OrderProductOptions { get; set; } = new List<OrderProductOption>();
}