namespace CloudBite.DTOs;

public record DashboardStatsResponse(
    decimal TodaysSales,
    int TodaysOrders,
    int ActiveTables,
    List<PopularItemDto> PopularItems,
    List<RecentOrderDto> RecentOrders
);

public record PopularItemDto(string Name, int OrderCount);

public record RecentOrderDto(
    Guid Id,
    string OrderNumber,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt
);
