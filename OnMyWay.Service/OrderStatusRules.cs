using OnMyWay.Data.Enums;

namespace OnMyWay.Service;

public static class OrderStatusRules
{
    private static readonly Dictionary<enOrderStatus, HashSet<enOrderStatus>> _map = new()
    {
        { enOrderStatus.Pending, new HashSet<enOrderStatus> { enOrderStatus.Accepted, enOrderStatus.Declined } },
        { enOrderStatus.Accepted, new HashSet<enOrderStatus> { enOrderStatus.Preparing, enOrderStatus.Declined } },
        { enOrderStatus.Preparing, new HashSet<enOrderStatus> { enOrderStatus.OutForDelivery, enOrderStatus.Declined } },
        { enOrderStatus.OutForDelivery, new HashSet<enOrderStatus> { enOrderStatus.Delivered, enOrderStatus.Cancelled } },
        { enOrderStatus.Delivered, new HashSet<enOrderStatus>() },
        { enOrderStatus.Declined, new HashSet<enOrderStatus>() },
        { enOrderStatus.Cancelled, new HashSet<enOrderStatus>() }
    };

    public static bool CanTransition(enOrderStatus from, enOrderStatus to)
        => _map.TryGetValue(from, out var next) && next.Contains(to);

    public static IEnumerable<enOrderStatus> AllowedNext(enOrderStatus from)
        => _map.TryGetValue(from, out var next) ? next : Enumerable.Empty<enOrderStatus>();
}
