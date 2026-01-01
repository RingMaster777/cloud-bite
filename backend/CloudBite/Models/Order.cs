namespace CloudBite.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string OrderNumber { get; set; } = string.Empty;
    public Guid? TableId { get; set; }
    public string OrderType { get; set; } = "DineIn"; // DineIn, Takeaway, Delivery
    public string Status { get; set; } = "Pending"; // Pending, Preparing, Ready, Served, Cancelled
    public decimal TotalAmount { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? DiscountAmount { get; set; }
    public string? PaymentMethod { get; set; } // Cash, Card, Mobile
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    
    public List<OrderItem> OrderItems { get; set; } = new();
}
