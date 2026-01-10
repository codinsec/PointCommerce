using PointCommerce.Core.Marketplace;
using PointCommerce.Core.Shipping;

namespace PointCommerce.Engine.Plugins;

/// <summary>
/// Dispatcher for routing requests to appropriate plugins using .NET 10 Keyed Services.
/// </summary>
public interface IDispatcher
{
    /// <summary>
    /// Gets a marketplace connector by type
    /// </summary>
    /// <param name="marketplaceType">Marketplace type (e.g., "Trendyol", "Amazon")</param>
    /// <returns>Marketplace connector if found</returns>
    IMarketplaceConnector? GetMarketplaceConnector(string marketplaceType);

    /// <summary>
    /// Gets a shipping provider by ID
    /// </summary>
    /// <param name="providerId">Shipping provider ID (e.g., "ArasKargo")</param>
    /// <returns>Shipping provider if found</returns>
    IShippingProvider? GetShippingProvider(string providerId);

    /// <summary>
    /// Gets all available marketplace types
    /// </summary>
    IReadOnlyList<string> GetAvailableMarketplaceTypes();

    /// <summary>
    /// Gets all available shipping provider IDs
    /// </summary>
    IReadOnlyList<string> GetAvailableShippingProviderIds();
}

