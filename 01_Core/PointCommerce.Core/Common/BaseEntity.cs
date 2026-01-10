namespace PointCommerce.Core.Common;

/// <summary>
/// Base class for all domain entities.
/// TenantId is required for multi-tenant architecture.
/// </summary>
public abstract class BaseEntity : IAggregateRoot
{
    /// <summary>
    /// Unique identifier of the entity.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Required tenant identifier for multi-tenant architecture.
    /// Every entity must belong to a tenant.
    /// </summary>
    public required Guid TenantId { get; init; }

    /// <summary>
    /// Creation date and time of the entity (UTC).
    /// </summary>
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    /// Last update date and time of the entity (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Used for soft delete. Set to true when entity is deleted.
    /// </summary>
    public bool IsDeleted { get; set; }

    /// <summary>
    /// Automatically sets the update timestamp of the entity.
    /// </summary>
    public void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}

