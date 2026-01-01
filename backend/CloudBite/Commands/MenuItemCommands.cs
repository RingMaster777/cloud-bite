using CloudBite.Data;
using CloudBite.Models;
using CloudBite.DTOs;
using CloudBite.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Commands;

// Create MenuItem
public record CreateMenuItemCommand(
    string Name,
    string? Description,
    decimal Price,
    string Category,
    bool IsAvailable,
    string? ImageUrl
) : IRequest<MenuItemResponse>;

public class CreateMenuItemCommandHandler : IRequestHandler<CreateMenuItemCommand, MenuItemResponse>
{
    private readonly TenantDbContext _context;

    public CreateMenuItemCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItemResponse> Handle(CreateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = new MenuItem
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Category = request.Category,
            IsAvailable = request.IsAvailable,
            ImageUrl = request.ImageUrl
        };

        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync(cancellationToken);

        return new MenuItemResponse(
            menuItem.Id,
            menuItem.Name,
            menuItem.Description,
            menuItem.Price,
            menuItem.Category,
            menuItem.IsAvailable,
            menuItem.ImageUrl,
            menuItem.CreatedAt
        );
    }
}

// Update MenuItem
public record UpdateMenuItemCommand(
    Guid Id,
    string? Name,
    string? Description,
    decimal? Price,
    string? Category,
    bool? IsAvailable,
    string? ImageUrl
) : IRequest<MenuItemResponse>;

public class UpdateMenuItemCommandHandler : IRequestHandler<UpdateMenuItemCommand, MenuItemResponse>
{
    private readonly TenantDbContext _context;

    public UpdateMenuItemCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task<MenuItemResponse> Handle(UpdateMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = await _context.MenuItems.FindAsync(new object[] { request.Id }, cancellationToken);
        if (menuItem == null)
            throw new NotFoundException("Menu item not found");

        if (request.Name != null) menuItem.Name = request.Name;
        if (request.Description != null) menuItem.Description = request.Description;
        if (request.Price.HasValue) menuItem.Price = request.Price.Value;
        if (request.Category != null) menuItem.Category = request.Category;
        if (request.IsAvailable.HasValue) menuItem.IsAvailable = request.IsAvailable.Value;
        if (request.ImageUrl != null) menuItem.ImageUrl = request.ImageUrl;

        await _context.SaveChangesAsync(cancellationToken);

        return new MenuItemResponse(
            menuItem.Id,
            menuItem.Name,
            menuItem.Description,
            menuItem.Price,
            menuItem.Category,
            menuItem.IsAvailable,
            menuItem.ImageUrl,
            menuItem.CreatedAt
        );
    }
}

// Delete MenuItem
public record DeleteMenuItemCommand(Guid Id) : IRequest;

public class DeleteMenuItemCommandHandler : IRequestHandler<DeleteMenuItemCommand>
{
    private readonly TenantDbContext _context;

    public DeleteMenuItemCommandHandler(TenantDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteMenuItemCommand request, CancellationToken cancellationToken)
    {
        var menuItem = await _context.MenuItems.FindAsync(new object[] { request.Id }, cancellationToken);
        if (menuItem == null)
            throw new NotFoundException("Menu item not found");

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
