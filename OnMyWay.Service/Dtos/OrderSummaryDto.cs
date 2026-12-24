namespace OnMyWay.Service.Dtos;

public class OrderSummaryDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public int LineCount { get; set; }
    public decimal Total { get; set; }
}
