namespace PointCommerce.Core.Events;

/// <summary>
/// Domain event raised when stock is updated.
/// Triggers stock synchronization across all channels.
/// </summary>
public record StockUpdatedEvent : IDomainEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    public required Guid TenantId { get; init; }

    /// <summary>
    /// Product SKU
    /// </summary>
    public required string Sku { get; init; }

    /// <summary>
    /// Warehouse identifier
    /// </summary>
    public required Guid WarehouseId { get; init; }

    /// <summary>
    /// New stock quantity
    /// </summary>
    public required int NewQuantity { get; init; }

    /// <summary>
    /// Previous stock quantity
    /// </summary>
    public int? PreviousQuantity { get; init; }

    /// <summary>
    /// Operation type that caused the update
    /// </summary>
    public required string OperationType { get; init; }
}

