using PointCommerce.Core.Marketplace;
using PointCommerce.Core.Shipping;

namespace PointCommerce.Engine.Plugins;

/// <summary>
/// Implementation of IDispatcher using plugin loader.
/// </summary>
public class Dispatcher : IDispatcher
{
    private readonly IPluginLoader _pluginLoader;

    public Dispatcher(IPluginLoader pluginLoader)
    {
        _pluginLoader = pluginLoader;
    }

    public IMarketplaceConnector? GetMarketplaceConnector(string marketplaceType)
    {
        return _pluginLoader.GetMarketplaceConnector(marketplaceType);
    }

    public IShippingProvider? GetShippingProvider(string providerId)
    {
        return _pluginLoader.GetShippingProvider(providerId);
    }

    public IReadOnlyList<string> GetAvailableMarketplaceTypes()
    {
        return _pluginLoader.GetMarketplaceConnectors()
            .Select(c => c.MarketplaceType)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<string> GetAvailableShippingProviderIds()
    {
        return _pluginLoader.GetShippingProviders()
            .Select(p => p.ProviderId)
            .ToList()
            .AsReadOnly();
    }
}

