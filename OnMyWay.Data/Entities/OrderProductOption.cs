namespace OnMyWay.Data.Entities;

public class OrderProductOption
{
    public int Id { get; set; }
    public int OrderLineID { get; set; }
    public int ProductOptionID { get; set; }
    public decimal PriceSnapshot { get; set; }

    public OrderLine OrderLine { get; set; } = null!;
    public ProductOption ProductOption { get; set; } = null!;
}