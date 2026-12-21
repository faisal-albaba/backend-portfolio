namespace OnMyWay.Data.Entities;

public class StoreScheduleOverride : BaseEntity
{
    public int StoreID { get; set; }
    public DateTime DateUtc { get; set; }
    public bool IsClosed { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartRangeUtc { get; set; }
    public DateTime EndRangeUtc { get; set; }

    public Store Store { get; set; } = null!;
}