namespace OnMyWay.Data.Entities;

public class StoreScheduleOverride
{
    public int Id { get; set; }
    public int StoreID { get; set; }
    public DateTime Date { get; set; }
    public bool IsClosed { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime StartRange { get; set; }
    public DateTime EndRange { get; set; }

    public Store Store { get; set; } = null!;
}