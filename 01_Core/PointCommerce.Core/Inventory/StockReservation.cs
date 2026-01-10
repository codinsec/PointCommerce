using PointCommerce.Core.Common;

namespace PointCommerce.Core.Inventory;

/// <summary>
/// Represents a stock reservation for an order.
/// Prevents overselling by reserving stock when an order is created.
/// </summary>
public class StockReservation : BaseEntity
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
    /// Reserved quantity
    /// </summary>
    public required int ReservedQuantity { get; set; }

    /// <summary>
    /// Order identifier this reservation belongs to
    /// </summary>
    public required Guid OrderId { get; set; }

    /// <summary>
    /// Reservation status
    /// </summary>
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;

    /// <summary>
    /// Reservation expiration date (if applicable)
    /// </summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>
    /// Checks if reservation is still active
    /// </summary>
    public bool IsActive()
    {
        if (Status != ReservationStatus.Active)
            return false;

        if (ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow)
            return false;

        return true;
    }
}

/// <summary>
/// Stock reservation status enumeration
/// </summary>
public enum ReservationStatus
{
    /// <summary>
    /// Reservation is active
    /// </summary>
    Active = 1,

    /// <summary>
    /// Reservation has been fulfilled (stock shipped)
    /// </summary>
    Fulfilled = 2,

    /// <summary>
    /// Reservation has been released (order cancelled)
    /// </summary>
    Released = 3,

    /// <summary>
    /// Reservation has expired
    /// </summary>
    Expired = 4
}

