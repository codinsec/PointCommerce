using PointCommerce.Persistence.Interceptors;

namespace PointCommerce.Engine.Tenants;

/// <summary>
/// Provides access to the current tenant context.
/// Implementation of ITenantContextAccessor for EF Core interceptor.
/// </summary>
public class TenantContextAccessor : ITenantContextAccessor
{
    private readonly TenantContext _tenantContext;

    public TenantContextAccessor(TenantContext tenantContext)
    {
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Gets the current tenant schema name
    /// </summary>
    public string? GetCurrentSchema()
    {
        return _tenantContext.SchemaName;
    }

    /// <summary>
    /// Gets the current tenant ID
    /// </summary>
    public Guid? GetCurrentTenantId()
    {
        return _tenantContext.TenantId;
    }
}

