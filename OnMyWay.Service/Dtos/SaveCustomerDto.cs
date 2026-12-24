using System.ComponentModel.DataAnnotations;
using OnMyWay.Data.Enums;

namespace OnMyWay.Service.Dtos;

public class SaveCustomerDto
{
    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[0-9]{10,15}$", ErrorMessage = "Use 10 to 15 digits only.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(200)]
    public string? Email { get; set; }

    [EnumDataType(typeof(enGender))]
    public enGender Gender { get; set; }
}
