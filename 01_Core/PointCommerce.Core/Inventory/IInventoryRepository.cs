namespace PointCommerce.Core.Inventory;

/// <summary>
/// Repository interface for inventory management operations.
/// Implementation will be in Infrastructure layer.
/// </summary>
public interface IInventoryRepository
{
    /// <summary>
    /// Gets current stock quantity for a SKU in a warehouse
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Current stock quantity</returns>
    Task<int> GetStockQuantityAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets available stock (total stock - reserved stock) for a SKU in a warehouse
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Available stock quantity</returns>
    Task<int> GetAvailableStockAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets reserved stock quantity for a SKU in a warehouse
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Reserved stock quantity</returns>
    Task<int> GetReservedStockAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a stock update record
    /// </summary>
    /// <param name="stockUpdate">Stock update entity</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created stock update</returns>
    Task<StockUpdate> CreateStockUpdateAsync(StockUpdate stockUpdate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a stock reservation
    /// </summary>
    /// <param name="reservation">Stock reservation entity</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created reservation</returns>
    Task<StockReservation> CreateReservationAsync(StockReservation reservation, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets active reservations for an order
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active reservations</returns>
    Task<IReadOnlyList<StockReservation>> GetReservationsByOrderAsync(
        Guid orderId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Releases a stock reservation
    /// </summary>
    /// <param name="reservationId">Reservation identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Released reservation</returns>
    Task<StockReservation> ReleaseReservationAsync(
        Guid reservationId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if sufficient stock is available (available stock >= required quantity)
    /// </summary>
    /// <param name="sku">Product SKU</param>
    /// <param name="warehouseId">Warehouse identifier</param>
    /// <param name="quantity">Required quantity</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if sufficient stock is available, false otherwise</returns>
    Task<bool> IsStockAvailableAsync(
        string sku, 
        Guid warehouseId, 
        int quantity, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

