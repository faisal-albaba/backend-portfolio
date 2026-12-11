namespace OnMyWay.Service.Dtos;

public class StoreDetailsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public bool IsPaused { get; set; }
    public decimal DeliveryFee { get; set; }
    public int ProductCount { get; set; }
}
