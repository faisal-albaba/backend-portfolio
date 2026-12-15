namespace OnMyWay.Data.Entities;

public class UserLocation : BaseEntity
{
    public string LocationName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string BuildingNO { get; set; } = string.Empty;
    public string Floor { get; set; } = string.Empty;
    public int CoordinatesID { get; set; }
    public int UserID { get; set; }
    public string? Notes { get; set; }

    public Coordinates Coordinates { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
