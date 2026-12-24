namespace OnMyWay.Data.Entities;

public class CartLine : BaseEntity
{
    public int CartId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }

    public Cart Cart { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public ICollection<CartLineOption> Options { get; set; } = new List<CartLineOption>();
}
