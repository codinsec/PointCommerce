using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PointCommerce.Infrastructure.Caching;
using PointCommerce.Infrastructure.Logging;
using StackExchange.Redis;

namespace PointCommerce.Infrastructure.Extensions;

/// <summary>
/// Extension methods for Infrastructure layer dependency injection configuration.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Infrastructure layer services (Logging, Caching)
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Logging
        services.AddScoped<ILoggerService, SerilogLoggerService>();

        // Redis Cache
        var redisConnectionString = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Connection string 'Redis' not found.");

        services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(redisConnectionString));

        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}

