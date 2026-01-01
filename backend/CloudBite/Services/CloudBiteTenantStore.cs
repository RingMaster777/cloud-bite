using CloudBite.Data;
using CloudBite.Models;
using Finbuckle.MultiTenant.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace CloudBite.Services;

public class CloudBiteTenantStore : IMultiTenantStore<CloudBiteTenantInfo>
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public CloudBiteTenantStore(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<CloudBiteTenantInfo?> TryGetAsync(string identifier)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Subdomain == identifier && t.IsActive);

        if (tenant == null) return null;

        var connectionString = _configuration.GetConnectionString("DefaultConnection")!;

        return new CloudBiteTenantInfo
        {
            Id = tenant.Id.ToString(),
            Identifier = tenant.Subdomain,
            Name = tenant.Name,
            ConnectionString = connectionString,
            SchemaName = tenant.SchemaName,
            SubscriptionPlan = tenant.SubscriptionPlan,
            SubscriptionExpiry = tenant.SubscriptionExpiry,
            IsActive = tenant.IsActive
        };
    }

    public async Task<IEnumerable<CloudBiteTenantInfo>> GetAllAsync()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection")!;
        
        var tenants = await _context.Tenants
            .Where(t => t.IsActive)
            .ToListAsync();

        return tenants.Select(t => new CloudBiteTenantInfo
        {
            Id = t.Id.ToString(),
            Identifier = t.Subdomain,
            Name = t.Name,
            ConnectionString = connectionString,
            SchemaName = t.SchemaName,
            SubscriptionPlan = t.SubscriptionPlan,
            SubscriptionExpiry = t.SubscriptionExpiry,
            IsActive = t.IsActive
        });
    }

    public async Task<CloudBiteTenantInfo?> TryGetByIdentifierAsync(string identifier)
    {
        return await TryGetAsync(identifier);
    }

    public async Task<bool> TryAddAsync(CloudBiteTenantInfo tenantInfo)
    {
        // This is handled by TenantsController, so we don't need to implement it
        return await Task.FromResult(false);
    }

    public async Task<bool> TryUpdateAsync(CloudBiteTenantInfo tenantInfo)
    {
        // Update existing tenant
        var tenant = await _context.Tenants.FindAsync(Guid.Parse(tenantInfo.Id!));
        if (tenant == null) return false;

        tenant.Name = tenantInfo.Name!;
        tenant.SubscriptionPlan = tenantInfo.SubscriptionPlan!;
        tenant.SubscriptionExpiry = tenantInfo.SubscriptionExpiry;
        tenant.IsActive = tenantInfo.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TryRemoveAsync(string identifier)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Subdomain == identifier);
        
        if (tenant == null) return false;

        _context.Tenants.Remove(tenant);
        await _context.SaveChangesAsync();
        return true;
    }
}
