using System.ComponentModel.DataAnnotations;
using OnMyWay.Data.Enums;

namespace OnMyWay.Service.Dtos;

public class ChangeOrderStatusDto
{
    [EnumDataType(typeof(enOrderStatus))]
    public enOrderStatus NewStatus { get; set; }

    [MaxLength(200)]
    public string? Reason { get; set; }

    public int? DriverId { get; set; }
}
