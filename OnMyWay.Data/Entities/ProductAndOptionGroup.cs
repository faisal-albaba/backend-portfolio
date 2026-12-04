namespace OnMyWay.Data.Entities;

public class ProductAndOptionGroup
{
    public int Id { get; set; }
    public int OptionGroupID { get; set; }
    public int ProductID { get; set; }
    public byte MinQty { get; set; }
    public byte MaxQty { get; set; }
    public bool IsRequired { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public OptionGroup OptionGroup { get; set; } = null!;
    public Product Product { get; set; } = null!;
}