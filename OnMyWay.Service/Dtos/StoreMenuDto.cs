namespace OnMyWay.Service.Dtos;

public class StoreMenuDto
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public List<MenuSectionDto> Sections { get; set; } = new List<MenuSectionDto>();
}
