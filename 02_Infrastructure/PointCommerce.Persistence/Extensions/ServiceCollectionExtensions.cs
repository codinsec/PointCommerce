using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PointCommerce.Core.Inventory;
using PointCommerce.Core.Orders;
using PointCommerce.Core.Products;
using PointCommerce.Core.Tenants;
using PointCommerce.Persistence.Data;
using PointCommerce.Persistence.Interceptors;
using PointCommerce.Persistence.Repositories;

namespace PointCommerce.Persistence.Extensions;

/// <summary>
/// Extension methods for Persistence layer dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Persistence layer services (EF Core, DbContext, Repositories)
    /// </summary>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        // Register TenantSchemaInterceptor
        services.AddScoped<TenantSchemaInterceptor>();

        // Register DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });

        // Register Repositories
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();

        return services;
    }
}

