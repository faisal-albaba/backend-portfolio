using OnMyWay.Data.Enums;

namespace OnMyWay.Service;

public class CustomerDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Gender { get; set; } = string.Empty;
}
