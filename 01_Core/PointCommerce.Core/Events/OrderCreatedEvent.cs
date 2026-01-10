namespace PointCommerce.Core.Events;

/// <summary>
/// Domain event raised when a new order is created.
/// Triggers stock reservation and notifications.
/// </summary>
public record OrderCreatedEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    public required Guid TenantId { get; init; }

    /// <summary>
    /// Order identifier
    /// </summary>
    public required Guid OrderId { get; init; }

    /// <summary>
    /// Order number
    /// </summary>
    public required string OrderNumber { get; init; }

    /// <summary>
    /// Marketplace type
    /// </summary>
    public required string MarketplaceType { get; init; }

    /// <summary>
    /// External order ID from marketplace
    /// </summary>
    public required string ExternalOrderId { get; init; }

    /// <summary>
    /// Total order amount
    /// </summary>
    public required decimal TotalAmount { get; init; }

    /// <summary>
    /// Currency code
    /// </summary>
    public required string Currency { get; init; }
}

