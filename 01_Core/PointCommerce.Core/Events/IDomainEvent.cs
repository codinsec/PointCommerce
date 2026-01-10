namespace PointCommerce.Core.Events;

/// <summary>
/// Marker interface for domain events.
/// Domain events represent something that happened in the domain.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Event identifier
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// Event occurrence timestamp (UTC)
    /// </summary>
    DateTime OccurredAt { get; }

    /// <summary>
    /// Tenant identifier (for multi-tenancy)
    /// </summary>
    Guid TenantId { get; }
}

