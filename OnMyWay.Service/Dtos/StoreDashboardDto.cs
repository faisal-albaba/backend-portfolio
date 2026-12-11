using System.Collections.Generic;

namespace OnMyWay.Service.Dtos;

public class StoreDashboardDto
{
    public int TodayOrderCount { get; set; }
    public decimal TodayRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
    public List<TopProductDto> TopProducts { get; set; } = new();
    public Dictionary<string, int> ActiveOrders { get; set; } = new();
}
