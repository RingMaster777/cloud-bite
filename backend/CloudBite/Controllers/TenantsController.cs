using CloudBite.DTOs;
using CloudBite.Services;
using Microsoft.AspNetCore.Mvc;

namespace CloudBite.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly TenantService _tenantService;
    private readonly EmailService _emailService;
    private readonly ILogger<TenantsController> _logger;

    public TenantsController(
        TenantService tenantService, 
        EmailService emailService,
        ILogger<TenantsController> logger)
    {
        _tenantService = tenantService;
        _emailService = emailService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<TenantResponse>> Register([FromBody] RegisterTenantRequest request)
    {
        var tenant = await _tenantService.CreateTenantAsync(
            request.Name,
            request.Subdomain,
            request.OwnerEmail,
            request.OwnerPassword
        );

        // Send welcome email (fire and forget)
        _ = _emailService.SendWelcomeEmailAsync(request.OwnerEmail, tenant.Name, tenant.Subdomain);

        var response = new TenantResponse(
            tenant.Id,
            tenant.Name,
            tenant.Subdomain,
            tenant.SubscriptionPlan,
            tenant.SubscriptionExpiry,
            tenant.IsActive
        );

        return CreatedAtAction(nameof(GetTenant), new { id = tenant.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TenantResponse>> GetTenant(Guid id)
    {
        var tenant = await _tenantService.GetByIdAsync(id);
        if (tenant == null)
            return NotFound();

        var response = new TenantResponse(
            tenant.Id,
            tenant.Name,
            tenant.Subdomain,
            tenant.SubscriptionPlan,
            tenant.SubscriptionExpiry,
            tenant.IsActive
        );

        return Ok(response);
    }
}
