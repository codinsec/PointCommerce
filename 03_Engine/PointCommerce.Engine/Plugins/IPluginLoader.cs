using PointCommerce.Core.Marketplace;
using PointCommerce.Core.Shipping;

namespace PointCommerce.Engine.Plugins;

/// <summary>
/// Interface for loading and managing plugins at runtime.
/// </summary>
public interface IPluginLoader
{
    /// <summary>
    /// Loads all plugins from the plugins directory
    /// </summary>
    /// <param name="pluginsPath">Path to plugins directory</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of loaded plugin information</returns>
    Task<IReadOnlyList<PluginInfo>> LoadPluginsAsync(string pluginsPath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all loaded marketplace connectors
    /// </summary>
    IReadOnlyList<IMarketplaceConnector> GetMarketplaceConnectors();

    /// <summary>
    /// Gets all loaded shipping providers
    /// </summary>
    IReadOnlyList<IShippingProvider> GetShippingProviders();

    /// <summary>
    /// Gets a marketplace connector by type
    /// </summary>
    IMarketplaceConnector? GetMarketplaceConnector(string marketplaceType);

    /// <summary>
    /// Gets a shipping provider by ID
    /// </summary>
    IShippingProvider? GetShippingProvider(string providerId);
}

/// <summary>
/// Information about a loaded plugin
/// </summary>
public record PluginInfo
{
    /// <summary>
    /// Plugin name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Plugin version
    /// </summary>
    public string? Version { get; init; }

    /// <summary>
    /// Plugin file path
    /// </summary>
    public required string FilePath { get; init; }

    /// <summary>
    /// Plugin type (Marketplace, Shipping, etc.)
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Loaded successfully
    /// </summary>
    public bool IsLoaded { get; init; }

    /// <summary>
    /// Error message if loading failed
    /// </summary>
    public string? ErrorMessage { get; init; }
}

