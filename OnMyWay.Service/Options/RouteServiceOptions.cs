using System.ComponentModel.DataAnnotations;

namespace OnMyWay.Service.Options;

public class RouteServiceOptions
{
    [Required]
    public string BaseAddress { get; set; } = string.Empty;

    [Range(1, 60)]
    public int TimeoutSeconds { get; set; }

    [Range(5, 100)]
    public int EstimateSpeedKmPerHour { get; set; }
}
