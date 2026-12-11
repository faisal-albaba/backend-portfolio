namespace OnMyWay.Data.Entities;

public class OrderCodeCounter : BaseEntity
{
    public string YearMonth { get; set; } = string.Empty;
    public int NextCounter { get; set; }
}
