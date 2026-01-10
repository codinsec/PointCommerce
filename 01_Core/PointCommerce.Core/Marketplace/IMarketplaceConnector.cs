using PointCommerce.Core.Orders;
using PointCommerce.Core.Products;

namespace PointCommerce.Core.Marketplace;

/// <summary>
/// Interface for marketplace connector plugins.
/// Each marketplace (Trendyol, Amazon, etc.) implements this interface.
/// </summary>
public interface IMarketplaceConnector
{
    /// <summary>
    /// Gets the marketplace type identifier (e.g., "Trendyol", "Amazon")
    /// </summary>
    string MarketplaceType { get; }

    /// <summary>
    /// Gets an order from the marketplace by external order ID
    /// </summary>
    /// <param name="externalOrderId">External order ID from marketplace</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>GlobalOrder mapped from marketplace format</returns>
    Task<GlobalOrder> GetOrderAsync(string externalOrderId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets multiple orders from the marketplace within a date range
    /// </summary>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of orders</returns>
    Task<IReadOnlyList<GlobalOrder>> GetOrdersAsync(
        DateTime startDate, 
        DateTime endDate, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates order status on the marketplace
    /// </summary>
    /// <param name="externalOrderId">External order ID</param>
    /// <param name="status">New order status</param>
    /// <param name="trackingNumber">Tracking number (if shipped)</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if update was successful</returns>
    Task<bool> UpdateOrderStatusAsync(
        string externalOrderId, 
        OrderStatus status, 
        string? trackingNumber, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Syncs product to marketplace
    /// </summary>
    /// <param name="product">Product to sync</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>External product ID from marketplace</returns>
    Task<string> SyncProductAsync(GlobalProduct product, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates product stock on marketplace
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="quantity">Stock quantity</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if update was successful</returns>
    Task<bool> UpdateStockAsync(string sku, int quantity, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates product price on marketplace
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="price">New price</param>
    /// <param name="currency">Currency code</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if update was successful</returns>
    Task<bool> UpdatePriceAsync(
        string sku, 
        decimal price, 
        string currency, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

