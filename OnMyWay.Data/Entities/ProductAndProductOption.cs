namespace OnMyWay.Data.Entities;

public class ProductAndProductOption : BaseEntity
{
    public int ProductOptionID { get; set; }
    public int ProductID { get; set; }
    public int OptionGroupID { get; set; }
    public decimal Price { get; set; }

    public ProductOption ProductOption { get; set; } = null!;
    public Product Product { get; set; } = null!;
    public OptionGroup OptionGroup { get; set; } = null!;
}
