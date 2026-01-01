using CloudBite.Models;
using Microsoft.EntityFrameworkCore;
using Finbuckle.MultiTenant.Abstractions;

namespace CloudBite.Data;

public class TenantDbContext : DbContext
{
    private readonly ITenantInfo? _tenantInfo;

    public TenantDbContext(DbContextOptions<TenantDbContext> options, IMultiTenantContextAccessor<CloudBiteTenantInfo>? multiTenantContextAccessor = null)
        : base(options)
    {
        _tenantInfo = multiTenantContextAccessor?.MultiTenantContext?.TenantInfo;
    }

    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Table> Tables => Set<Table>();
    public DbSet<User> Users => Set<User>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        if (_tenantInfo is CloudBiteTenantInfo tenantInfo && !string.IsNullOrEmpty(tenantInfo.SchemaName))
        {
            options.UseNpgsql(tenantInfo.ConnectionString, 
                o => o.MigrationsHistoryTable("__EFMigrationsHistory", tenantInfo.SchemaName)
                       .MigrationsAssembly("CloudBite"))
                .ConfigureWarnings(w => 
                    w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Set default schema for all tables based on tenant
        if (_tenantInfo is CloudBiteTenantInfo tenantInfo && !string.IsNullOrEmpty(tenantInfo.SchemaName))
        {
            modelBuilder.HasDefaultSchema(tenantInfo.SchemaName);
        }

        // MenuItem
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable("menu_items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
        });

        // Order
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("orders");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.OrderType).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.TaxAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.DiscountAmount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PaymentMethod).HasMaxLength(20);
            entity.HasMany(e => e.OrderItems)
                  .WithOne()
                  .HasForeignKey(oi => oi.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // OrderItem
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("order_items");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
        });

        // Table
        modelBuilder.Entity<Table>(entity =>
        {
            entity.ToTable("tables");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TableNumber).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
        });

        // User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
        });
    }
}
