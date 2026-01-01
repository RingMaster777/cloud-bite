using CloudBite.Data;
using CloudBite.Models;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using CloudBite.Hubs;
using CloudBite.Services;
using MediatR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Commands;

// Create Order
public record CreateOrderCommand(
    Guid? TableId,
    string OrderType,
    List<OrderItemDto> Items
) : IRequest<OrderResponse>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    private readonly TenantDbContext _context;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly TenantService _tenantService;

    public CreateOrderCommandHandler(
        TenantDbContext context, 
        IHubContext<OrderHub> hubContext,
        TenantService tenantService)
    {
        _context = context;
        _hubContext = hubContext;
        _tenantService = tenantService;
    }

    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.Items == null || request.Items.Count == 0)
            throw new BadRequestException("Order must have at least one item");

        // Get menu items to calculate total
        var menuItemIds = request.Items.Select(i => i.MenuItemId).ToList();
        var menuItems = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        if (menuItems.Count != menuItemIds.Distinct().Count())
            throw new BadRequestException("One or more menu items not found");

        var total = request.Items.Sum(item => 
            menuItems[item.MenuItemId].Price * item.Quantity);

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            TableId = request.TableId,
            OrderType = request.OrderType,
            Status = "Pending",
            TotalAmount = total,
            OrderItems = request.Items.Select(item => new OrderItem
            {
                MenuItemId = item.MenuItemId,
                Quantity = item.Quantity,
                Price = menuItems[item.MenuItemId].Price,
                Notes = item.Notes
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        // Send SignalR notification
        var tenantId = _tenantService.GetCurrentTenantId();
        await _hubContext.Clients.Group($"tenant_{tenantId}")
            .SendAsync("NewOrder", new { orderId = order.Id, orderNumber = order.OrderNumber }, cancellationToken);

        var orderItems = order.OrderItems.Select(oi => new OrderItemResponse(
            oi.Id,
            oi.MenuItemId,
            menuItems[oi.MenuItemId].Name,
            oi.Quantity,
            oi.Price,
            oi.Notes
        )).ToList();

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
            orderItems
        );
    }
}

// Update Order Status
public record UpdateOrderStatusCommand(Guid Id, string Status) : IRequest;

public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand>
{
    private readonly TenantDbContext _context;
    private readonly IHubContext<OrderHub> _hubContext;
    private readonly TenantService _tenantService;

    public UpdateOrderStatusCommandHandler(
        TenantDbContext context, 
        IHubContext<OrderHub> hubContext,
        TenantService tenantService)
    {
        _context = context;
        _hubContext = hubContext;
        _tenantService = tenantService;
    }

    public async Task Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.FindAsync(new object[] { request.Id }, cancellationToken);
        if (order == null)
            throw new NotFoundException("Order not found");

        order.Status = request.Status;

        if (request.Status == "Served" || request.Status == "Cancelled")
            order.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Send SignalR notification
        var tenantId = _tenantService.GetCurrentTenantId();
        await _hubContext.Clients.Group($"tenant_{tenantId}")
            .SendAsync("OrderStatusUpdated", request.Id, request.Status, cancellationToken);
    }
}

// Complete Order (add payment, tax, discount)
public record CompleteOrderCommand(
    Guid Id,
    string PaymentMethod,
    decimal? TaxPercentage,
    decimal? DiscountAmount
) : IRequest<OrderResponse>;

public class CompleteOrderCommandHandler : IRequestHandler<CompleteOrderCommand, OrderResponse>
{
    private readonly TenantDbContext _context;

    public CompleteOrderCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponse> Handle(CompleteOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == request.Id, cancellationToken);
            
        if (order == null)
            throw new NotFoundException("Order not found");

        order.PaymentMethod = request.PaymentMethod;
        order.DiscountAmount = request.DiscountAmount ?? 0;

        if (request.TaxPercentage.HasValue)
        {
            var subtotal = order.TotalAmount - order.DiscountAmount.Value;
            order.TaxAmount = subtotal * (request.TaxPercentage.Value / 100);
            order.TotalAmount = subtotal + order.TaxAmount.Value;
        }

        order.Status = "Completed";
        order.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var menuItems = await _context.MenuItems
            .Where(m => order.OrderItems.Select(oi => oi.MenuItemId).Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        var orderItems = order.OrderItems.Select(oi => new OrderItemResponse(
            oi.Id,
            oi.MenuItemId,
            menuItems[oi.MenuItemId].Name,
            oi.Quantity,
            oi.Price,
            oi.Notes
        )).ToList();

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
            orderItems
        );
    }
}
