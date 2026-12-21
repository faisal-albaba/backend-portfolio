using System.ComponentModel.DataAnnotations;
using OnMyWay.Data.Enums;

namespace OnMyWay.Service.Dtos;

public class PlaceOrderDto
{
    [Range(1, int.MaxValue)]
    public int DeliveryAddressId { get; set; }

    [EnumDataType(typeof(enPaymentMethod))]
    public enPaymentMethod PaymentMethod { get; set; }

    [MaxLength(200)]
    public string? Note { get; set; }
}
