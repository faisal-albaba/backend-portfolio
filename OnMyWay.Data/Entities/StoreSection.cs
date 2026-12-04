namespace OnMyWay.Data.Entities;

public class StoreSection
{
    public int Id { get; set; }
    public int StoreID { get; set; }
    public int SectionID { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Store Store { get; set; } = null!;
    public Section Section { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}