namespace PointCommerce.Core.Orders;

/// <summary>
/// Repository interface for order management operations.
/// Implementation will be in Infrastructure layer.
/// </summary>
public interface IOrderRepository
{
    /// <summary>
    /// Gets an order by its unique identifier
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <param name="tenantId">Tenant identifier (for multi-tenancy)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order if found, null otherwise</returns>
    Task<GlobalOrder?> GetByIdAsync(Guid orderId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an order by external order ID and marketplace type
    /// </summary>
    /// <param name="externalOrderId">External order ID from marketplace</param>
    /// <param name="marketplaceType">Marketplace type</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order if found, null otherwise</returns>
    Task<GlobalOrder?> GetByExternalOrderIdAsync(
        string externalOrderId, 
        string marketplaceType, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an order by internal order number
    /// </summary>
    /// <param name="orderNumber">Internal order number</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Order if found, null otherwise</returns>
    Task<GlobalOrder?> GetByOrderNumberAsync(string orderNumber, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orders by status
    /// </summary>
    /// <param name="status">Order status</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of orders with the specified status</returns>
    Task<IReadOnlyList<GlobalOrder>> GetByStatusAsync(OrderStatus status, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets orders within a date range
    /// </summary>
    /// <param name="startDate">Start date (inclusive)</param>
    /// <param name="endDate">End date (inclusive)</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of orders within the date range</returns>
    Task<IReadOnlyList<GlobalOrder>> GetByDateRangeAsync(
        DateTime startDate, 
        DateTime endDate, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new order
    /// </summary>
    /// <param name="order">Order entity to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created order</returns>
    Task<GlobalOrder> CreateAsync(GlobalOrder order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing order
    /// </summary>
    /// <param name="order">Order entity to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated order</returns>
    Task<GlobalOrder> UpdateAsync(GlobalOrder order, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if an external order ID already exists for a marketplace and tenant
    /// </summary>
    /// <param name="externalOrderId">External order ID</param>
    /// <param name="marketplaceType">Marketplace type</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if order exists, false otherwise</returns>
    Task<bool> ExistsByExternalOrderIdAsync(
        string externalOrderId, 
        string marketplaceType, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

