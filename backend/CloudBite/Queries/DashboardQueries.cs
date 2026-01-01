using CloudBite.Data;
using CloudBite.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Queries;

// Get Dashboard Stats
public record GetDashboardStatsQuery : IRequest<DashboardStatsResponse>;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsResponse>
{
    private readonly TenantDbContext _context;

    public GetDashboardStatsQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatsResponse> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        // Today's sales
        var todaysSales = await _context.Orders
            .Where(o => o.CreatedAt >= today && (o.Status == "Completed" || o.Status == "Served"))
            .SumAsync(o => o.TotalAmount, cancellationToken);

        // Today's order count
        var todaysOrders = await _context.Orders
            .CountAsync(o => o.CreatedAt >= today, cancellationToken);

        // Active tables
        var activeTables = await _context.Tables
            .CountAsync(t => t.Status == "Occupied", cancellationToken);

        // Popular items (last 30 days)
        var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);
        var popularItems = await _context.OrderItems
            .Where(oi => _context.Orders.Any(o => o.Id == oi.OrderId && o.CreatedAt >= thirtyDaysAgo))
            .GroupBy(oi => oi.MenuItemId)
            .Select(g => new { MenuItemId = g.Key, Count = g.Sum(oi => oi.Quantity) })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .ToListAsync(cancellationToken);

        var menuItemIds = popularItems.Select(p => p.MenuItemId).ToList();
        var menuItems = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var popularItemDtos = popularItems.Select(p => new PopularItemDto(
            menuItems.ContainsKey(p.MenuItemId) ? menuItems[p.MenuItemId].Name : "Unknown",
            p.Count
        )).ToList();

        // Recent orders
        var recentOrders = await _context.Orders
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .Select(o => new RecentOrderDto(
                o.Id,
                o.OrderNumber,
                o.Status,
                o.TotalAmount,
                o.CreatedAt
            ))
            .ToListAsync(cancellationToken);

        return new DashboardStatsResponse(
            todaysSales,
            todaysOrders,
            activeTables,
            popularItemDtos,
            recentOrders
        );
    }
}
