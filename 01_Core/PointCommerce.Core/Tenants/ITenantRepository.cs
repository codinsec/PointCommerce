namespace PointCommerce.Core.Tenants;

/// <summary>
/// Repository interface for tenant management operations.
/// Implementation will be in Infrastructure layer.
/// </summary>
public interface ITenantRepository
{
    /// <summary>
    /// Gets a tenant by its unique identifier
    /// </summary>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant if found, null otherwise</returns>
    Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a tenant by its slug
    /// </summary>
    /// <param name="slug">Tenant slug</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant if found, null otherwise</returns>
    Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a tenant by its schema name
    /// </summary>
    /// <param name="schemaName">Database schema name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant if found, null otherwise</returns>
    Task<Tenant?> GetBySchemaNameAsync(string schemaName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active tenants
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active tenants</returns>
    Task<IReadOnlyList<Tenant>> GetActiveTenantsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new tenant
    /// </summary>
    /// <param name="tenant">Tenant entity to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created tenant</returns>
    Task<Tenant> CreateAsync(Tenant tenant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing tenant
    /// </summary>
    /// <param name="tenant">Tenant entity to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated tenant</returns>
    Task<Tenant> UpdateAsync(Tenant tenant, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a slug is already in use
    /// </summary>
    /// <param name="slug">Slug to check</param>
    /// <param name="excludeTenantId">Tenant ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if slug is available, false otherwise</returns>
    Task<bool> IsSlugAvailableAsync(string slug, Guid? excludeTenantId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a schema name is already in use
    /// </summary>
    /// <param name="schemaName">Schema name to check</param>
    /// <param name="excludeTenantId">Tenant ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if schema name is available, false otherwise</returns>
    Task<bool> IsSchemaNameAvailableAsync(string schemaName, Guid? excludeTenantId = null, CancellationToken cancellationToken = default);
}

