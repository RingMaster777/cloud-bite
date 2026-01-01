using Finbuckle.MultiTenant.Abstractions;

namespace CloudBite.Models;

public class CloudBiteTenantInfo : ITenantInfo
{
    public string? Id { get; set; }
    public string? Identifier { get; set; } // Subdomain
    public string? Name { get; set; }
    public string? ConnectionString { get; set; }
    public string? SchemaName { get; set; }
    public string? SubscriptionPlan { get; set; }
    public DateTime SubscriptionExpiry { get; set; }
    public bool IsActive { get; set; }
}
