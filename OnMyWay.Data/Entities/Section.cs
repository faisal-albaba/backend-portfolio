namespace OnMyWay.Data.Entities;

public class Section
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<StoreSection> StoreSections { get; set; } = new List<StoreSection>();
}