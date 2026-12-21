using System.ComponentModel.DataAnnotations;

namespace OnMyWay.Service.Dtos;

public class SaveAddressDto
{
    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string City { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Area { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Street { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string BuildingNo { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Floor { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    [Range(-90.0, 90.0)]
    public decimal Latitude { get; set; }

    [Range(-180.0, 180.0)]
    public decimal Longitude { get; set; }
}
