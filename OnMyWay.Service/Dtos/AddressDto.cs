namespace OnMyWay.Service.Dtos;

public class AddressDto
{
    public int Id { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string BuildingNO { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Notes { get; set; }
    public int CoordinatesID { get; set; }
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
}
