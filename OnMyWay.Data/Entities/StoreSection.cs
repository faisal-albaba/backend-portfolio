namespace OnMyWay.Data.Entities;

public class StoreSection : BaseEntity
{
    public int StoreID { get; set; }
    public int SectionID { get; set; }
    public int DisplayOrder { get; set; }

    public Store Store { get; set; } = null!;
    public Section Section { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}