namespace OnMyWay.Data.Entities;

public class CartLineOption : BaseEntity
{
    public int CartLineId { get; set; }
    public int ProductOptionId { get; set; }

    public CartLine CartLine { get; set; } = null!;
    public ProductOption ProductOption { get; set; } = null!;
}
