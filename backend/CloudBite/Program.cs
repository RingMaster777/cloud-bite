using CloudBite.Data;
using CloudBite.Middleware;
using CloudBite.Services;
using CloudBite.Hubs;
using CloudBite.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Serilog;
using Finbuckle.MultiTenant;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/cloudbite-.txt",
        rollingInterval: Serilog.RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
        retainedFileCountLimit: 30)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "CloudBite")
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog((context, loggerConfig) =>
    loggerConfig
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext());

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database - AppDb for tenant metadata
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Finbuckle MultiTenant Configuration
builder.Services.AddScoped<CloudBiteTenantStore>();
builder.Services.AddMultiTenant<CloudBiteTenantInfo>()
    .WithDelegateStrategy(async context =>
    {
        var httpContext = context as HttpContext;
        if (httpContext == null) return null;
        
        // For login endpoint, check query string first
        if (httpContext.Request.Path.StartsWithSegments("/auth/login") && 
            httpContext.Request.Query.TryGetValue("subdomain", out var subdomainParam))
        {
            return subdomainParam.ToString();
        }
        
        // Extract subdomain from host
        var host = httpContext.Request.Host.Host;
        var parts = host.Split('.');
        if (parts.Length > 2)  // e.g., "rashik-pizza.localhost"
        {
            return parts[0];
        }
        
        return null;
    })
    .WithStore<CloudBiteTenantStore>(ServiceLifetime.Scoped);

// TenantDbContext - registered with options pattern for Finbuckle
builder.Services.AddDbContext<TenantDbContext>((serviceProvider, options) =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString("DefaultConnection")!;
    options.UseNpgsql(connectionString);
});

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<TenantService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<EmailService>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
        
        // For SignalR
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });

// SignalR
builder.Services.AddSignalR();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

var logger = app.Services.GetRequiredService<ILogger<Program>>();
logger.LogInformation("=== CloudBite Application Starting ===");
logger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CloudBite API v1");
        c.RoutePrefix = string.Empty;
    });
    logger.LogInformation("Swagger UI enabled at /");
}

// Request logging middleware
app.Use(async (context, next) =>
{
    logger.LogInformation("HTTP Request: {Method} {Path} - Client: {RemoteIP}",
        context.Request.Method,
        context.Request.Path,
        context.Connection.RemoteIpAddress);
    
    try
    {
        await next();
        logger.LogInformation("HTTP Response: {Method} {Path} - Status: {StatusCode}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Unhandled exception in request: {Method} {Path}",
            context.Request.Method,
            context.Request.Path);
        throw;
    }
});

app.UseCors("AllowAll");

// Only use HTTPS redirect in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Custom middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<OrderHub>("/hubs/orders");

// Health check
app.MapGet("/health", (ILogger<Program> logger) =>
{
    logger.LogInformation("Health check endpoint called");
    return Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
});

app.Run();
