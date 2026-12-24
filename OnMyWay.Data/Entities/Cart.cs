namespace OnMyWay.Data.Entities;

public class Cart : BaseEntity
{
    public int CustomerId { get; set; }
    public int? StoreId { get; set; }

    public User Customer { get; set; } = null!;
    public Store? Store { get; set; }
    public ICollection<CartLine> Lines { get; set; } = new List<CartLine>();
}
