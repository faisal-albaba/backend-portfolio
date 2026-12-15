namespace OnMyWay.Service.Dtos;

public class AddressDto
{
    public int Id { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string BuildingNO { get; set; } = string.Empty;
    public string Floor { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class OrderStatusChangeDto
{
    public string OldStatus { get; set; } = string.Empty;
    public string NewStatus { get; set; } = string.Empty;
    public DateTime ChangedAtUtc { get; set; }
    public string? Reason { get; set; }
}

public class OrderLineOptionDto
{
    public string OptionName { get; set; } = string.Empty;
    public decimal ExtraPrice { get; set; }
}

public class OrderLineDto
{
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductPrice { get; set; }
    public int Quantity { get; set; }
    public string? Note { get; set; }
    public decimal LineTotal { get; set; }
    public List<OrderLineOptionDto> Options { get; set; } = new List<OrderLineOptionDto>();
}

public class OrderDetailsDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public decimal ItemsTotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public AddressDto DeliveryAddress { get; set; } = null!;
    public string? DriverName { get; set; }
    public List<OrderLineDto> Lines { get; set; } = new List<OrderLineDto>();
    public List<OrderStatusChangeDto> StatusHistory { get; set; } = new List<OrderStatusChangeDto>();
}

public class PagedResultDto<T>
{
    public List<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public class OrderSummaryDto
{
    public int OrderId { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public DateTime PlacedAtUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public int LineCount { get; set; }
    public decimal Total { get; set; }
}
