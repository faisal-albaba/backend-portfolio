namespace OnMyWay.Data.Entities;

public class ProductAndProductOption
{
    public int Id { get; set; }
    public int ProductOptionID { get; set; }
    public int ProductID { get; set; }
    public decimal Price { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ProductOption ProductOption { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
