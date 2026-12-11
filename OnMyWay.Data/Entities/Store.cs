namespace OnMyWay.Data.Entities;

public class Store : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public bool IsWorking { get; set; }
    public decimal DeliveryFee { get; set; }
    public int CoordinatesID { get; set; }
    public int StoreTypeID { get; set; }

    public Coordinates Coordinates { get; set; } = null!;
    public StoreType StoreType { get; set; } = null!;
    public ICollection<StoreWorkingHours> WorkingHours { get; set; } = new List<StoreWorkingHours>();
    public ICollection<StoreScheduleOverride> ScheduleOverrides { get; set; } = new List<StoreScheduleOverride>();
    public ICollection<StoreDeliveryZone> DeliveryZones { get; set; } = new List<StoreDeliveryZone>();
    public ICollection<StoreSection> StoreSections { get; set; } = new List<StoreSection>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}