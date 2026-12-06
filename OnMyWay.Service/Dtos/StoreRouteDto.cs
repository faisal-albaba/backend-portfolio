namespace OnMyWay.Service.Dtos;

public class StoreRouteDto
{
    public int StoreId { get; set; }
    public int AddressId { get; set; }
    public decimal DistanceKm { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsEstimate { get; set; }
}
