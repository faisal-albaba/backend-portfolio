namespace OnMyWay.Service.Dtos;

public class OptionGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MinQty { get; set; }
    public int MaxQty { get; set; }
    public List<ProductOptionDto> Options { get; set; } = new List<ProductOptionDto>();
}

public class ProductOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
