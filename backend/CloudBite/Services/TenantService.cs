using CloudBite.Data;
using CloudBite.Models;
using CloudBite.Exceptions;
using Microsoft.EntityFrameworkCore;
using Finbuckle.MultiTenant.Abstractions;
using Npgsql;

namespace CloudBite.Services;

public class TenantService
{
    private readonly AppDbContext _context;
    private readonly IMultiTenantContextAccessor<CloudBiteTenantInfo> _multiTenantContextAccessor;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TenantService> _logger;

    public TenantService(
        AppDbContext context, 
        IMultiTenantContextAccessor<CloudBiteTenantInfo> multiTenantContextAccessor, 
        IConfiguration configuration,
        ILogger<TenantService> logger)
    {
        _context = context;
        _multiTenantContextAccessor = multiTenantContextAccessor;
        _configuration = configuration;
        _logger = logger;
    }

    public Guid GetCurrentTenantId()
    {
        var tenantInfo = _multiTenantContextAccessor.MultiTenantContext?.TenantInfo;
        if (tenantInfo?.Id == null)
        {
            _logger.LogWarning("Tenant not found in MultiTenantContext");
            throw new UnauthorizedException("Tenant not found");
        }
        var tenantId = Guid.Parse(tenantInfo.Id);
        _logger.LogDebug("Current tenant ID retrieved: {TenantId}", tenantId);
        return tenantId;
    }

    public string GetCurrentSchema()
    {
        var tenantInfo = _multiTenantContextAccessor.MultiTenantContext?.TenantInfo as CloudBiteTenantInfo;
        if (string.IsNullOrEmpty(tenantInfo?.SchemaName))
        {
            _logger.LogWarning("Tenant schema not found in MultiTenantContext");
            throw new UnauthorizedException("Tenant schema not found");
        }
        _logger.LogDebug("Current tenant schema retrieved: {Schema}", tenantInfo.SchemaName);
        return tenantInfo.SchemaName;
    }

    public async Task<Tenant?> GetBySubdomainAsync(string subdomain)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.Subdomain == subdomain);
    }

    public async Task<Tenant?> GetByIdAsync(Guid id)
    {
        return await _context.Tenants.FindAsync(id);
    }

    public async Task<Tenant> CreateTenantAsync(string name, string subdomain, string ownerEmail, string ownerPassword)
    {
        _logger.LogInformation("Starting tenant creation: Name={Name}, Subdomain={Subdomain}, Email={Email}", 
            name, subdomain, ownerEmail);

        // Validate subdomain format
        if (!IsValidSubdomain(subdomain))
        {
            _logger.LogWarning("Invalid subdomain format attempted: {Subdomain}", subdomain);
            throw new BadRequestException("Invalid subdomain format. Use lowercase letters, numbers, and hyphens only.");
        }

        // Check if subdomain exists
        var exists = await _context.Tenants.AnyAsync(t => t.Subdomain == subdomain);
        if (exists)
        {
            _logger.LogWarning("Subdomain already exists: {Subdomain}", subdomain);
            throw new BadRequestException("Subdomain already taken");
        }

        // Create tenant
        var schemaName = $"tenant_{subdomain.Replace("-", "_")}";
        var tenant = new Tenant
        {
            Name = name,
            Subdomain = subdomain,
            SchemaName = schemaName,
            SubscriptionPlan = "FreeTrial",
            SubscriptionExpiry = DateTime.UtcNow.AddDays(14),
            IsActive = true
        };

        _context.Tenants.Add(tenant);
        await _context.SaveChangesAsync();

        try
        {
            _logger.LogDebug("Creating tenant schema: {SchemaName}", schemaName);
            // Create schema using EF Core approach
            await CreateTenantSchemaAsync(schemaName);

            _logger.LogDebug("Creating owner user for tenant: {TenantId}", tenant.Id);
            // Create owner user
            await CreateOwnerUserAsync(schemaName, ownerEmail, ownerPassword);

            _logger.LogInformation("Tenant {TenantName} ({TenantId}) created successfully with subdomain {Subdomain}", 
                name, tenant.Id, subdomain);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create schema for tenant {TenantId}: {ErrorMessage}", tenant.Id, ex.Message);
            
            if (ex.InnerException != null)
            {
                _logger.LogError(ex.InnerException, "Inner exception: {InnerMessage}", ex.InnerException.Message);
            }
            
            // Rollback tenant creation
            _context.Tenants.Remove(tenant);
            await _context.SaveChangesAsync();
            throw new BadRequestException($"Failed to create tenant: {ex.InnerException?.Message ?? ex.Message}");
        }

        return tenant;
    }

    private async Task CreateTenantSchemaAsync(string schemaName)
    {
        var connString = _configuration.GetConnectionString("DefaultConnection")!;
        
        try
        {
            // Create schema using minimal SQL - only what's absolutely necessary
            _logger.LogDebug("Creating schema: {SchemaName}", schemaName);
            await using var connection = new NpgsqlConnection(connString);
            await connection.OpenAsync();
            
            await using var command = new NpgsqlCommand($"CREATE SCHEMA IF NOT EXISTS {schemaName}", connection);
            await command.ExecuteNonQueryAsync();
            _logger.LogDebug("Schema created successfully: {SchemaName}", schemaName);

            _logger.LogInformation("Schema {SchemaName} created successfully", schemaName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating schema {SchemaName}", schemaName);
            throw;
        }
    }

    private async Task CreateOwnerUserAsync(string schemaName, string email, string password)
    {
        var connString = _configuration.GetConnectionString("DefaultConnection")!;
        
        _logger.LogDebug("Creating owner user in schema {SchemaName}", schemaName);
        
        // Use raw SQL for inserting the user - simpler than trying to use DbContext during setup
        await using var connection = new NpgsqlConnection(connString);
        await connection.OpenAsync();
        
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var userId = Guid.NewGuid();
        
        var sql = $@"
            INSERT INTO {schemaName}.users (""Id"", ""Email"", ""PasswordHash"", ""FullName"", ""Role"", ""IsActive"", ""CreatedAt"")
            VALUES (@Id, @Email, @PasswordHash, @FullName, @Role, @IsActive, @CreatedAt)";
            
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", userId);
        command.Parameters.AddWithValue("@Email", email);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@FullName", "Owner");
        command.Parameters.AddWithValue("@Role", "Owner");
        command.Parameters.AddWithValue("@IsActive", true);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
        
        try
        {
            await command.ExecuteNonQueryAsync();
            _logger.LogInformation("Owner user created in schema {SchemaName} with email {Email}", schemaName, email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create owner user in schema {SchemaName}", schemaName);
            throw;
        }
    }

    private bool IsValidSubdomain(string subdomain)
    {
        if (string.IsNullOrWhiteSpace(subdomain) || subdomain.Length < 3 || subdomain.Length > 50)
            return false;
        
        return System.Text.RegularExpressions.Regex.IsMatch(subdomain, "^[a-z0-9]+(?:-[a-z0-9]+)*$");
    }
}
