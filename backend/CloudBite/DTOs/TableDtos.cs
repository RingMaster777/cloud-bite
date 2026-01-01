namespace CloudBite.DTOs;

public record CreateTableDto(
    string TableNumber,
    int Capacity
);

public record UpdateTableDto(
    string? TableNumber,
    int? Capacity,
    string? Status
);

public record TableResponse(
    Guid Id,
    string TableNumber,
    int Capacity,
    string Status,
    DateTime CreatedAt
);
