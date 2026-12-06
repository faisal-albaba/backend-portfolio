namespace OnMyWay.Service.Dtos;

public class CartLineDto
{
    public int CartLineId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new List<string>();
    public string? Note { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}
