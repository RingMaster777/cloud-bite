using CloudBite.Data;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Queries;

// Get All MenuItems
public record GetMenuItemsQuery(string? Category) : IRequest<List<MenuItemResponse>>;

public class GetMenuItemsQueryHandler : IRequestHandler<GetMenuItemsQuery, List<MenuItemResponse>>
{
    private readonly TenantDbContext _context;

    public GetMenuItemsQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<List<MenuItemResponse>> Handle(GetMenuItemsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.MenuItems.AsQueryable();

        if (!string.IsNullOrEmpty(request.Category))
            query = query.Where(m => m.Category == request.Category);

        var items = await query.OrderBy(m => m.Name).ToListAsync(cancellationToken);

        return items.Select(m => new MenuItemResponse(
            m.Id,
            m.Name,
            m.Description,
            m.Price,
            m.Category,
            m.IsAvailable,
            m.ImageUrl,
            m.CreatedAt
        )).ToList();
    }
}

// Get MenuItem By Id
public record GetMenuItemByIdQuery(Guid Id) : IRequest<MenuItemResponse>;

public class GetMenuItemByIdQueryHandler : IRequestHandler<GetMenuItemByIdQuery, MenuItemResponse>
{
    private readonly TenantDbContext _context;

    public GetMenuItemByIdQueryHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItemResponse> Handle(GetMenuItemByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.MenuItems.FindAsync(new object[] { request.Id }, cancellationToken);
        if (item == null)
            throw new NotFoundException("Menu item not found");

        return new MenuItemResponse(
            item.Id,
            item.Name,
            item.Description,
            item.Price,
            item.Category,
            item.IsAvailable,
            item.ImageUrl,
            item.CreatedAt
        );
    }
}
