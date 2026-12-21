namespace OnMyWay.Data.Entities;

public class StoreDeliveryZone : BaseEntity
{
    public int StoreID { get; set; }
    public string ZoneName { get; set; } = string.Empty;
    public decimal DeliveryFees { get; set; }

    public Store Store { get; set; } = null!;
}

