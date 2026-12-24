namespace OnMyWay.Service.Dtos;

public class MenuSectionDto
{
    public string Name { get; set; } = string.Empty;
    public List<ProductDto> Products { get; set; } = new List<ProductDto>();
}
