namespace OnMyWay.Data.Entities;

public class StoreType : BaseEntity
{
    public string TypeName { get; set; } = string.Empty;

    public ICollection<Store> Stores { get; set; } = new List<Store>();
}