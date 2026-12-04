using OnMyWay.Data.Enums;

namespace OnMyWay.Data.Entities;

public class User
{
    public int Id { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public enGender Gender { get; set; }
    public string? Email { get; set; }

    public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}