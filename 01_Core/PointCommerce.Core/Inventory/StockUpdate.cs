using PointCommerce.Core.Common;

namespace PointCommerce.Core.Inventory;

/// <summary>
/// Represents a stock update operation.
/// Used for tracking stock movements and reservations.
/// </summary>
public class StockUpdate : BaseEntity
{
    /// <summary>
    /// Product SKU (or variant SKU)
    /// </summary>
    public required string Sku { get; set; }

    /// <summary>
    /// Warehouse identifier
    /// </summary>
    public required Guid WarehouseId { get; set; }

    /// <summary>
    /// Quantity change (positive for increase, negative for decrease)
    /// </summary>
    public required int Quantity { get; set; }

    /// <summary>
    /// Type of stock operation
    /// </summary>
    public required StockOperationType OperationType { get; set; }

    /// <summary>
    /// Reference identifier (e.g., Order ID for reservations)
    /// </summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>
    /// Reference type (e.g., "Order", "Adjustment", "Transfer")
    /// </summary>
    public string? ReferenceType { get; set; }

    /// <summary>
    /// Notes about this stock update
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Stock quantity after this update
    /// </summary>
    public int? StockAfterUpdate { get; set; }
}

