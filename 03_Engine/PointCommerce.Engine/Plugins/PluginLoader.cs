using System.Reflection;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using PointCommerce.Core.Marketplace;
using PointCommerce.Core.Shipping;

namespace PointCommerce.Engine.Plugins;

/// <summary>
/// Loads plugins from DLL files at runtime.
/// </summary>
public class PluginLoader : IPluginLoader
{
    private readonly ILogger<PluginLoader> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly List<IMarketplaceConnector> _marketplaceConnectors = new();
    private readonly List<IShippingProvider> _shippingProviders = new();
    private readonly Dictionary<string, IMarketplaceConnector> _marketplaceConnectorMap = new();
    private readonly Dictionary<string, IShippingProvider> _shippingProviderMap = new();

    public PluginLoader(ILogger<PluginLoader> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IReadOnlyList<PluginInfo>> LoadPluginsAsync(
        string pluginsPath, 
        CancellationToken cancellationToken = default)
    {
        var pluginInfos = new List<PluginInfo>();

        if (!Directory.Exists(pluginsPath))
        {
            _logger.LogWarning("Plugins directory not found: {PluginsPath}", pluginsPath);
            return pluginInfos;
        }

        var pluginFiles = Directory.GetFiles(pluginsPath, "*.dll", SearchOption.TopDirectoryOnly);

        foreach (var pluginFile in pluginFiles)
        {
            try
            {
                var pluginInfo = await LoadPluginAsync(pluginFile, cancellationToken);
                pluginInfos.Add(pluginInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load plugin: {PluginFile}", pluginFile);
                pluginInfos.Add(new PluginInfo
                {
                    Name = Path.GetFileName(pluginFile),
                    FilePath = pluginFile,
                    Type = "Unknown",
                    IsLoaded = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        _logger.LogInformation(
            "Loaded {Count} plugins: {MarketplaceCount} marketplace, {ShippingCount} shipping",
            pluginInfos.Count(p => p.IsLoaded),
            _marketplaceConnectors.Count,
            _shippingProviders.Count);

        return pluginInfos;
    }

    private async Task<PluginInfo> LoadPluginAsync(string pluginFile, CancellationToken cancellationToken)
    {
        await Task.Yield(); // Make method async

        var assembly = Assembly.LoadFrom(pluginFile);
        var pluginName = Path.GetFileNameWithoutExtension(pluginFile);

        // Find marketplace connectors
        var marketplaceTypes = assembly.GetTypes()
            .Where(t => typeof(IMarketplaceConnector).IsAssignableFrom(t) 
                        && !t.IsInterface 
                        && !t.IsAbstract);

        foreach (var type in marketplaceTypes)
        {
            try
            {
                // Check if constructor requires HttpClient
                var constructor = type.GetConstructors()
                    .FirstOrDefault(c => c.GetParameters().Any(p => p.ParameterType == typeof(HttpClient)));

                IMarketplaceConnector connector;
                if (constructor != null)
                {
                    var httpClient = _httpClientFactory.CreateClient();
                    connector = (IMarketplaceConnector)Activator.CreateInstance(type, httpClient)!;
                }
                else
                {
                    connector = (IMarketplaceConnector)Activator.CreateInstance(type)!;
                }

                _marketplaceConnectors.Add(connector);
                _marketplaceConnectorMap[connector.MarketplaceType] = connector;

                _logger.LogInformation(
                    "Loaded marketplace connector: {MarketplaceType} from {PluginFile}",
                    connector.MarketplaceType,
                    pluginFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to instantiate marketplace connector: {Type}", type.Name);
            }
        }

        // Find shipping providers
        var shippingTypes = assembly.GetTypes()
            .Where(t => typeof(IShippingProvider).IsAssignableFrom(t) 
                        && !t.IsInterface 
                        && !t.IsAbstract);

        foreach (var type in shippingTypes)
        {
            try
            {
                // Check if constructor requires HttpClient
                var constructor = type.GetConstructors()
                    .FirstOrDefault(c => c.GetParameters().Any(p => p.ParameterType == typeof(HttpClient)));

                IShippingProvider provider;
                if (constructor != null)
                {
                    var httpClient = _httpClientFactory.CreateClient();
                    provider = (IShippingProvider)Activator.CreateInstance(type, httpClient)!;
                }
                else
                {
                    provider = (IShippingProvider)Activator.CreateInstance(type)!;
                }

                _shippingProviders.Add(provider);
                _shippingProviderMap[provider.ProviderId] = provider;

                _logger.LogInformation(
                    "Loaded shipping provider: {ProviderId} from {PluginFile}",
                    provider.ProviderId,
                    pluginFile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to instantiate shipping provider: {Type}", type.Name);
            }
        }

        return new PluginInfo
        {
            Name = pluginName,
            FilePath = pluginFile,
            Type = marketplaceTypes.Any() ? "Marketplace" : shippingTypes.Any() ? "Shipping" : "Unknown",
            IsLoaded = true,
            Version = assembly.GetName().Version?.ToString()
        };
    }

    public IReadOnlyList<IMarketplaceConnector> GetMarketplaceConnectors()
    {
        return _marketplaceConnectors.AsReadOnly();
    }

    public IReadOnlyList<IShippingProvider> GetShippingProviders()
    {
        return _shippingProviders.AsReadOnly();
    }

    public IMarketplaceConnector? GetMarketplaceConnector(string marketplaceType)
    {
        _marketplaceConnectorMap.TryGetValue(marketplaceType, out var connector);
        return connector;
    }

    public IShippingProvider? GetShippingProvider(string providerId)
    {
        _shippingProviderMap.TryGetValue(providerId, out var provider);
        return provider;
    }
}

