namespace OnMyWay.Data.Entities;

public class Section : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<StoreSection> StoreSections { get; set; } = new List<StoreSection>();
}