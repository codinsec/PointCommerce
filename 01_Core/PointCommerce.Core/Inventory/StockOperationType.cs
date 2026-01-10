namespace PointCommerce.Core.Inventory;

/// <summary>
/// Stock operation type enumeration.
/// Defines the type of stock movement operation.
/// </summary>
public enum StockOperationType
{
    /// <summary>
    /// Increase stock quantity
    /// </summary>
    Increase = 1,

    /// <summary>
    /// Decrease stock quantity
    /// </summary>
    Decrease = 2,

    /// <summary>
    /// Set stock quantity to a specific value
    /// </summary>
    Set = 3,

    /// <summary>
    /// Reserve stock for an order
    /// </summary>
    Reserve = 4,

    /// <summary>
    /// Release reserved stock
    /// </summary>
    Release = 5
}

