using PointCommerce.Core.Orders;

namespace PointCommerce.Core.Events;

/// <summary>
/// Domain event raised when order status changes.
/// Triggers marketplace updates and notifications.
/// </summary>
public record OrderStatusChangedEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    public required Guid TenantId { get; init; }

    /// <summary>
    /// Order identifier
    /// </summary>
    public required Guid OrderId { get; init; }

    /// <summary>
    /// Previous order status
    /// </summary>
    public required OrderStatus PreviousStatus { get; init; }

    /// <summary>
    /// New order status
    /// </summary>
    public required OrderStatus NewStatus { get; init; }

    /// <summary>
    /// Marketplace type
    /// </summary>
    public required string MarketplaceType { get; init; }

    /// <summary>
    /// External order ID from marketplace
    /// </summary>
    public required string ExternalOrderId { get; init; }

    /// <summary>
    /// Tracking number (if status is Shipped)
    /// </summary>
    public string? TrackingNumber { get; init; }
}

