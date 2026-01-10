using Microsoft.EntityFrameworkCore;
using PointCommerce.Core.Common;
using PointCommerce.Core.Inventory;
using PointCommerce.Core.Orders;
using PointCommerce.Core.Products;
using PointCommerce.Core.Tenants;
using PointCommerce.Persistence.Configurations;
using PointCommerce.Persistence.Interceptors;

namespace PointCommerce.Persistence.Data;

/// <summary>
/// Main database context for the application.
/// Handles multi-tenant schema isolation using EF Core interceptors.
/// </summary>
public class ApplicationDbContext : DbContext
{
    private readonly TenantSchemaInterceptor _tenantSchemaInterceptor;

    /// <summary>
    /// Current tenant schema name (set by interceptor)
    /// </summary>
    public string? CurrentSchema { get; set; }

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        TenantSchemaInterceptor tenantSchemaInterceptor) 
        : base(options)
    {
        _tenantSchemaInterceptor = tenantSchemaInterceptor;
    }

    // DbSets
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<GlobalOrder> Orders => Set<GlobalOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<GlobalProduct> Products => Set<GlobalProduct>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<CategoryMapping> CategoryMappings => Set<CategoryMapping>();
    public DbSet<StockUpdate> StockUpdates => Set<StockUpdate>();
    public DbSet<StockReservation> StockReservations => Set<StockReservation>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // This should be configured via DI, but fallback for design-time
            optionsBuilder.UseNpgsql();
        }

        // Add tenant schema interceptor
        optionsBuilder.AddInterceptors(_tenantSchemaInterceptor);

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply entity configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Configure schema for all entities (will be overridden by interceptor at runtime)
        // Default schema is set, but interceptor will change it per tenant
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.ClrType.IsSubclassOf(typeof(BaseEntity)))
            {
                // Schema will be set dynamically by interceptor
                // But we set a default here for design-time migrations
                entityType.SetSchema("public");
            }
        }
    }
}

