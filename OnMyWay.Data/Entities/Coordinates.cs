namespace OnMyWay.Data.Entities;

public class Coordinates
{
    public int Id { get; set; }
    public decimal Longitude { get; set; }
    public decimal Latitude { get; set; }
    public bool IsDeleted { get; set; }

    public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
    public ICollection<Store> Stores { get; set; } = new List<Store>();
}