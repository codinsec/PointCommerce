using PointCommerce.Core.Tenants;

namespace PointCommerce.Engine.Tenants;

/// <summary>
/// Implementation of ITenantResolver.
/// Resolves tenant information from database.
/// </summary>
public class TenantResolver : ITenantResolver
{
    private readonly ITenantRepository _tenantRepository;

    public TenantResolver(ITenantRepository tenantRepository)
    {
        _tenantRepository = tenantRepository;
    }

    public async Task<TenantContext?> ResolveAsync(string tenantIdentifier, CancellationToken cancellationToken = default)
    {
        var tenant = await _tenantRepository.GetBySlugAsync(tenantIdentifier, cancellationToken);

        if (tenant == null || !tenant.IsActive())
            return null;

        return new TenantContext
        {
            TenantId = tenant.Id,
            SchemaName = tenant.SchemaName,
            Slug = tenant.Slug
        };
    }

    public async Task<TenantContext?> ResolveByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        var tenant = await _tenantRepository.GetByIdAsync(tenantId, cancellationToken);

        if (tenant == null || !tenant.IsActive())
            return null;

        return new TenantContext
        {
            TenantId = tenant.Id,
            SchemaName = tenant.SchemaName,
            Slug = tenant.Slug
        };
    }
}

