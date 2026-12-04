namespace OnMyWay.Data.Entities;

public class ProductOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ProductAndProductOption> ProductOptions { get; set; } = new List<ProductAndProductOption>();
    public ICollection<OrderProductOption> OrderProductOptions { get; set; } = new List<OrderProductOption>();
}