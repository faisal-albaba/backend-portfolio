namespace OnMyWay.Service.Dtos;

public class NewCartLineDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public bool IsSoldOut { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public bool StoreIsPaused { get; set; }
    public List<OptionGroupDto> OptionGroups { get; set; } = new List<OptionGroupDto>();
    public List<int> ChosenOptionIds { get; set; } = new List<int>();
    public int Quantity { get; set; }
    public int StockQuantity { get; set; }
    public int? CartStoreId { get; set; }
}
