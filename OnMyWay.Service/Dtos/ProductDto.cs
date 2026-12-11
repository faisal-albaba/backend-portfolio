namespace OnMyWay.Service.Dtos;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsSoldOut { get; set; }
    public int StockQuantity { get; set; }
    public List<OptionGroupDto> OptionGroups { get; set; } = new List<OptionGroupDto>();
}
