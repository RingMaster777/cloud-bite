using CloudBite.Services;

namespace CloudBite.Middleware;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantMiddleware> _logger;

    public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, TenantService tenantService)
    {
        // Skip for public endpoints
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.Contains("/auth/register") ||
            path.Contains("/tenants/register") ||
            path.Contains("/health") ||
            path.Contains("/swagger") ||
            path.Contains("/hubs/"))
        {
            await _next(context);
            return;
        }

        // Special handling for login - extract subdomain from query param or body
        if (path.Contains("/auth/login"))
        {
            // Try to get subdomain from query parameter first
            var subdomain = context.Request.Query["subdomain"].ToString();

            // If not in query, try to extract from hostname
            if (string.IsNullOrEmpty(subdomain))
            {
                var host = context.Request.Host.Host;
                subdomain = ExtractSubdomain(host);
            }

            if (string.IsNullOrEmpty(subdomain))
            {
                _logger.LogWarning("Login request without subdomain");
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new { error = "Subdomain required. Use ?subdomain=your-subdomain or subdomain.localhost" });
                return;
            }

            // Get tenant and validate
            var tenant = await tenantService.GetBySubdomainAsync(subdomain);
            if (tenant == null || !tenant.IsActive)
            {
                _logger.LogWarning("Tenant not found or inactive for subdomain: {Subdomain}", subdomain);
                context.Response.StatusCode = 403;
                await context.Response.WriteAsJsonAsync(new { error = "Tenant not found or inactive" });
                return;
            }

            context.Items["TenantId"] = tenant.Id;
            context.Items["TenantSchema"] = tenant.SchemaName;
            _logger.LogInformation("Login request for tenant {TenantId} ({Subdomain})", tenant.Id, subdomain);

            await _next(context);
            return;
        }

        // Extract subdomain for other endpoints
        var hostName = context.Request.Host.Host;
        var subdomainName = ExtractSubdomain(hostName);

        if (string.IsNullOrEmpty(subdomainName))
        {
            _logger.LogWarning("Request received without subdomain from host: {Host}", hostName);
            context.Response.StatusCode = 400;
            await context.Response.WriteAsJsonAsync(new { error = "Subdomain required" });
            return;
        }

        // Get tenant
        var tenantInfo = await tenantService.GetBySubdomainAsync(subdomainName);
        if (tenantInfo == null || !tenantInfo.IsActive)
        {
            _logger.LogWarning("Tenant not found or inactive for subdomain: {Subdomain}", subdomainName);
            context.Response.StatusCode = 403;
            await context.Response.WriteAsJsonAsync(new { error = "Tenant not found or inactive" });
            return;
        }

        // Check subscription expiry
        if (tenantInfo.SubscriptionExpiry < DateTime.UtcNow)
        {
            _logger.LogWarning("Tenant subscription expired: {TenantId}", tenantInfo.Id);
            context.Response.StatusCode = 402;
            await context.Response.WriteAsJsonAsync(new { error = "Subscription expired" });
            return;
        }

        // Store in HttpContext
        context.Items["TenantId"] = tenantInfo.Id;
        context.Items["TenantSchema"] = tenantInfo.SchemaName;

        _logger.LogDebug("Request authorized for tenant: {TenantId} ({Subdomain})", tenantInfo.Id, subdomainName);

        await _next(context);
    }

    private string? ExtractSubdomain(string host)
    {
        // For local development
        if (host == "localhost" || host.StartsWith("127.") || host.StartsWith("192.168."))
            return "demo";

        var parts = host.Split('.');

        // subdomain.cloudbite.com -> subdomain
        return parts.Length > 2 ? parts[0] : null;
    }
}
