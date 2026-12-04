namespace OnMyWay.Data.Entities;

public class ProductAndOptionGroup : BaseEntity
{
    public int OptionGroupID { get; set; }
    public int ProductID { get; set; }
    public byte MinQty { get; set; }
    public byte MaxQty { get; set; }
    public bool IsRequired { get; set; }

    public OptionGroup OptionGroup { get; set; } = null!;
    public Product Product { get; set; } = null!;
}