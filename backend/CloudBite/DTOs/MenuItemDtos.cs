namespace CloudBite.DTOs;

public record CreateMenuItemDto(
    string Name,
    string? Description,
    decimal Price,
    string Category,
    bool IsAvailable,
    string? ImageUrl
);

public record UpdateMenuItemDto(
    string? Name,
    string? Description,
    decimal? Price,
    string? Category,
    bool? IsAvailable,
    string? ImageUrl
);

public record MenuItemResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    string Category,
    bool IsAvailable,
    string? ImageUrl,
    DateTime CreatedAt
);
