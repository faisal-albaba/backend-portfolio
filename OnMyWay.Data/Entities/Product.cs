namespace OnMyWay.Data.Entities;

public class Product
{
    public int Id { get; set; }
    public int StoreSectionID { get; set; }
    public int StoreID { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public StoreSection StoreSection { get; set; } = null!;
    public Store Store { get; set; } = null!;
    public ICollection<ProductAndOptionGroup> ProductOptionGroups { get; set; } = new List<ProductAndOptionGroup>();
    public ICollection<ProductAndProductOption> ProductOptions { get; set; } = new List<ProductAndProductOption>();
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}