namespace OnMyWay.Data.Entities;

public class StoreType
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;

    public ICollection<Store> Stores { get; set; } = new List<Store>();
}