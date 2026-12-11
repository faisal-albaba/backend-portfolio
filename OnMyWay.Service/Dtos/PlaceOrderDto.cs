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

public class PlacedOrderDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
