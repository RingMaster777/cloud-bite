namespace CloudBite.Models;

public class Table
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string TableNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Status { get; set; } = "Available"; // Available, Occupied, Reserved
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
