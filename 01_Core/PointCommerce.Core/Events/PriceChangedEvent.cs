namespace PointCommerce.Core.Events;

/// <summary>
/// Domain event raised when product price changes.
/// Triggers dynamic pricing and marketplace updates.
/// </summary>
public record PriceChangedEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    public required Guid TenantId { get; init; }

    /// <summary>
    /// Product identifier
    /// </summary>
    public required Guid ProductId { get; init; }

    /// <summary>
    /// Product SKU
    /// </summary>
    public required string Sku { get; init; }

    /// <summary>
    /// Previous price
    /// </summary>
    public required decimal PreviousPrice { get; init; }

    /// <summary>
    /// New price
    /// </summary>
    public required decimal NewPrice { get; init; }

    /// <summary>
    /// Currency code
    /// </summary>
    public required string Currency { get; init; }
}

