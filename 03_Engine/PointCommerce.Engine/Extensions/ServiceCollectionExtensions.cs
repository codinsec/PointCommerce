using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PointCommerce.Core.Tenants;
using PointCommerce.Engine.Plugins;
using PointCommerce.Engine.Tenants;
using PointCommerce.Persistence.Interceptors;

namespace PointCommerce.Engine.Extensions;

/// <summary>
/// Extension methods for Engine layer dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Engine layer services (TenantContext, PluginLoader, Dispatcher)
    /// </summary>
    public static IServiceCollection AddEngine(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Tenant Context (Scoped - per request)
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContextAccessor, TenantContextAccessor>();
        services.AddScoped<ITenantResolver, TenantResolver>();

        // HttpClient for plugins (HttpClientFactory)
        services.AddHttpClient();

        // Plugin Loader (Singleton - loaded once at startup)
        services.AddSingleton<IPluginLoader, PluginLoader>();

        // Dispatcher (Scoped - uses plugin loader)
        services.AddScoped<IDispatcher, Dispatcher>();

        // Load plugins at startup
        services.AddHostedService<PluginLoaderService>();

        return services;
    }
}

/// <summary>
/// Background service to load plugins at application startup.
/// </summary>
public class PluginLoaderService : IHostedService
{
    private readonly IPluginLoader _pluginLoader;
    private readonly IConfiguration _configuration;
    private readonly ILogger<PluginLoaderService> _logger;

    public PluginLoaderService(
        IPluginLoader pluginLoader,
        IConfiguration configuration,
        ILogger<PluginLoaderService> logger)
    {
        _pluginLoader = pluginLoader;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var pluginsPath = _configuration["Plugins:Path"] ?? "plugins";
        
        _logger.LogInformation("Loading plugins from: {PluginsPath}", pluginsPath);
        
        var plugins = await _pluginLoader.LoadPluginsAsync(pluginsPath, cancellationToken);
        
        _logger.LogInformation(
            "Plugin loading completed. Loaded {LoadedCount} plugins successfully",
            plugins.Count(p => p.IsLoaded));
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}

