namespace OnMyWay.Service.Dtos;

public class OrderLineDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }
    public decimal LineTotal { get; set; }
    public List<OrderLineOptionDto> Options { get; set; } = new List<OrderLineOptionDto>();
}
