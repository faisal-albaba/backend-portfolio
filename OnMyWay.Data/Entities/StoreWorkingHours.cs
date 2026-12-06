using OnMyWay.Data.Enums;

namespace OnMyWay.Data.Entities;

public class StoreWorkingHours : BaseEntity
{
    public int StoreID { get; set; }
    public enDayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }

    public Store Store { get; set; } = null!;
}