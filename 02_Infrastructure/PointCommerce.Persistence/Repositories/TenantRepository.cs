using Microsoft.EntityFrameworkCore;
using PointCommerce.Core.Tenants;
using PointCommerce.Persistence.Data;

namespace PointCommerce.Persistence.Repositories;

/// <summary>
/// Repository implementation for tenant management.
/// Note: Tenant table is in public schema, not tenant-specific.
/// </summary>
public class TenantRepository : ITenantRepository
{
    private readonly ApplicationDbContext _context;

    public TenantRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Tenant?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.Id == tenantId, cancellationToken);
    }

    public async Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.Slug == slug, cancellationToken);
    }

    public async Task<Tenant?> GetBySchemaNameAsync(string schemaName, CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .FirstOrDefaultAsync(t => t.SchemaName == schemaName, cancellationToken);
    }

    public async Task<IReadOnlyList<Tenant>> GetActiveTenantsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Tenants
            .Where(t => t.Status == TenantStatus.Active && t.IsSubscriptionActive())
            .ToListAsync(cancellationToken);
    }

    public async Task<Tenant> CreateAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        await _context.Tenants.AddAsync(tenant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return tenant;
    }

    public async Task<Tenant> UpdateAsync(Tenant tenant, CancellationToken cancellationToken = default)
    {
        tenant.MarkAsUpdated();
        _context.Tenants.Update(tenant);
        await _context.SaveChangesAsync(cancellationToken);
        return tenant;
    }

    public async Task<bool> IsSlugAvailableAsync(
        string slug, 
        Guid? excludeTenantId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tenants.Where(t => t.Slug == slug);

        if (excludeTenantId.HasValue)
        {
            query = query.Where(t => t.Id != excludeTenantId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> IsSchemaNameAvailableAsync(
        string schemaName, 
        Guid? excludeTenantId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _context.Tenants.Where(t => t.SchemaName == schemaName);

        if (excludeTenantId.HasValue)
        {
            query = query.Where(t => t.Id != excludeTenantId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }
}

