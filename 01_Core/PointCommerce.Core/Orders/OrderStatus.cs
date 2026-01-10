namespace PointCommerce.Core.Orders;

/// <summary>
/// Order status enumeration.
/// Represents the lifecycle states of an order.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Order is pending confirmation
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Order is confirmed and ready for processing
    /// </summary>
    Confirmed = 2,

    /// <summary>
    /// Order is awaiting shipment
    /// </summary>
    AwaitingShipment = 3,

    /// <summary>
    /// Order has been shipped
    /// </summary>
    Shipped = 4,

    /// <summary>
    /// Order has been delivered
    /// </summary>
    Delivered = 5,

    /// <summary>
    /// Order has been cancelled
    /// </summary>
    Cancelled = 6,

    /// <summary>
    /// Order has been returned
    /// </summary>
    Returned = 7
}

