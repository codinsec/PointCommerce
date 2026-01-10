namespace PointCommerce.Engine.Tenants;

/// <summary>
/// Represents the current tenant context in the request pipeline.
/// Used for multi-tenant data isolation.
/// </summary>
public class TenantContext
{
    /// <summary>
    /// Current tenant identifier
    /// </summary>
    public Guid? TenantId { get; set; }

    /// <summary>
    /// Current tenant schema name (for PostgreSQL schema-per-tenant)
    /// </summary>
    public string? SchemaName { get; set; }

    /// <summary>
    /// Tenant slug (for URL routing)
    /// </summary>
    public string? Slug { get; set; }

    /// <summary>
    /// Checks if tenant context is set
    /// </summary>
    public bool IsSet => TenantId.HasValue && !string.IsNullOrWhiteSpace(SchemaName);

    /// <summary>
    /// Clears the tenant context
    /// </summary>
    public void Clear()
    {
        TenantId = null;
        SchemaName = null;
        Slug = null;
    }
}

