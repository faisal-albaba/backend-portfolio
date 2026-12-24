namespace OnMyWay.Data.Entities;

public class OptionGroup : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public ICollection<ProductAndOptionGroup> ProductOptionGroups { get; set; } = new List<ProductAndOptionGroup>();
    public ICollection<ProductAndProductOption> ProductAndProductOptions { get; set; } = new List<ProductAndProductOption>();
}