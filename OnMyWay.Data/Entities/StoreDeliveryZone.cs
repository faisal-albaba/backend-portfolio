namespace OnMyWay.Data.Entities;

public class StoreDeliveryZone
{
    public int Id { get; set; }
    public int StoreID { get; set; }
    public string ZoneName { get; set; } = string.Empty;
    public int DeliveryFees { get; set; }

    public Store Store { get; set; } = null!;
}

