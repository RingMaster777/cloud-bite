namespace CloudBite.DTOs;

public record CreateOrderDto(
    Guid? TableId,
    string OrderType,
    List<OrderItemDto> Items
);

public record OrderItemDto(
    Guid MenuItemId,
    int Quantity,
    string? Notes
);

public record UpdateOrderStatusDto(string Status);

public record OrderResponse(
    Guid Id,
    string OrderNumber,
    Guid? TableId,
    string OrderType,
    string Status,
    decimal TotalAmount,
    decimal? TaxAmount,
    decimal? DiscountAmount,
    string? PaymentMethod,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    List<OrderItemResponse> Items
);

public record OrderItemResponse(
    Guid Id,
    Guid MenuItemId,
    string MenuItemName,
    int Quantity,
    decimal Price,
    string? Notes
);

public record CompleteOrderDto(
    string PaymentMethod,
    decimal? TaxPercentage,
    decimal? DiscountAmount
);
