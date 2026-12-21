namespace OnMyWay.Service.Dtos;

public class OptionGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MinOptions { get; set; }
    public int MaxOptions { get; set; }
    public List<ProductOptionDto> Options { get; set; } = new List<ProductOptionDto>();
}
