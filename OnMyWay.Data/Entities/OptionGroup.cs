namespace OnMyWay.Data.Entities;

public class OptionGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ProductAndOptionGroup> ProductOptionGroups { get; set; } = new List<ProductAndOptionGroup>();
}