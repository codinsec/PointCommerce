namespace PointCommerce.Engine.Tenants;

/// <summary>
/// Interface for resolving tenant information from request.
/// </summary>
public interface ITenantResolver
{
    /// <summary>
    /// Resolves tenant context from request (e.g., subdomain, header, route)
    /// </summary>
    /// <param name="tenantIdentifier">Tenant identifier (slug, subdomain, etc.)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant context if found, null otherwise</returns>
    Task<TenantContext?> ResolveAsync(string tenantIdentifier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resolves tenant context from tenant ID
    /// </summary>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Tenant context if found, null otherwise</returns>
    Task<TenantContext?> ResolveByIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
}

