namespace OnMyWay.Data.Enums;

public enum enOrderStatus : byte
{
    Pending = 1,
    Accepted = 2,
    OutForDelivery = 3,
    Delivered = 4,
    Declined = 5,
    Cancelled = 6,
    Preparing = 7
}
