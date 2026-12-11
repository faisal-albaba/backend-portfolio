namespace OnMyWay.Service.Dtos;

public class ProductSearchItemDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsSoldOut { get; set; }
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string MenuSectionName { get; set; } = string.Empty;
}
