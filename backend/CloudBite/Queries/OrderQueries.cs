using CloudBite.Data;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Queries;

// Get All Orders
public record GetOrdersQuery(string? Status) : IRequest<List<OrderResponse>>;

public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderResponse>>
{
    private readonly TenantDbContext _context;

    public GetOrdersQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<List<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Orders.Include(o => o.OrderItems).AsQueryable();

        if (!string.IsNullOrEmpty(request.Status))
            query = query.Where(o => o.Status == request.Status);

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync(cancellationToken);

        var allMenuItemIds = orders.SelectMany(o => o.OrderItems.Select(oi => oi.MenuItemId)).Distinct().ToList();
        var menuItems = await _context.MenuItems
            .Where(m => allMenuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        return orders.Select(o => new OrderResponse(
            o.Id,
            o.OrderNumber,
            o.TableId,
            o.OrderType,
            o.Status,
            o.TotalAmount,
            o.TaxAmount,
            o.DiscountAmount,
            o.PaymentMethod,
            o.CreatedAt,
            o.CompletedAt,
            o.OrderItems.Select(oi => new OrderItemResponse(
                oi.Id,
                oi.MenuItemId,
                menuItems.ContainsKey(oi.MenuItemId) ? menuItems[oi.MenuItemId].Name : "Unknown",
                oi.Quantity,
                oi.Price,
                oi.Notes
            )).ToList()
        )).ToList();
    }
}

// Get Order By Id
public record GetOrderByIdQuery(Guid Id) : IRequest<OrderResponse>;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    private readonly TenantDbContext _context;

    public GetOrderByIdQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
            
        if (order == null)
            throw new NotFoundException("Order not found");

        var menuItems = await _context.MenuItems
            .Where(m => order.OrderItems.Select(oi => oi.MenuItemId).Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        return new OrderResponse(
            order.Id,
            order.OrderNumber,
            order.TableId,
            order.OrderType,
            order.Status,
            order.TotalAmount,
            order.TaxAmount,
            order.DiscountAmount,
            order.PaymentMethod,
            order.CreatedAt,
            order.CompletedAt,
            order.OrderItems.Select(oi => new OrderItemResponse(
                oi.Id,
                oi.MenuItemId,
                menuItems[oi.MenuItemId].Name,
                oi.Quantity,
                oi.Price,
                oi.Notes
            )).ToList()
        );
    }
}
