using Microsoft.EntityFrameworkCore;
using PointCommerce.Core.Products;
using PointCommerce.Persistence.Data;

namespace PointCommerce.Persistence.Repositories;

/// <summary>
/// Repository implementation for product management.
/// </summary>
public class ProductRepository : BaseRepository<GlobalProduct>, IProductRepository
{
    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<GlobalProduct?> GetByMasterSkuAsync(
        string masterSku, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Variants)
            .Include(p => p.MarketplaceCategoryMappings)
            .FirstOrDefaultAsync(
                p => p.MasterSku == masterSku && p.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<GlobalProduct?> GetByBarcodeAsync(
        string barcode, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Variants)
            .Include(p => p.MarketplaceCategoryMappings)
            .FirstOrDefaultAsync(
                p => p.Barcode == barcode && p.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<GlobalProduct>> GetByCategoryAsync(
        Guid categoryId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Variants)
            .Where(p => p.LocalCategoryId == categoryId && p.TenantId == tenantId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GlobalProduct>> GetActiveProductsAsync(
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Variants)
            .Where(p => p.IsActive && p.TenantId == tenantId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GlobalProduct>> SearchAsync(
        string searchTerm, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        var term = searchTerm.ToLowerInvariant();

        return await DbSet
            .Include(p => p.Variants)
            .Where(p => p.TenantId == tenantId 
                        && (p.Name.ToLower().Contains(term) 
                            || p.MasterSku.ToLower().Contains(term)
                            || (p.Barcode != null && p.Barcode.ToLower().Contains(term))))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsMasterSkuAvailableAsync(
        string masterSku, 
        Guid tenantId, 
        Guid? excludeProductId = null, 
        CancellationToken cancellationToken = default)
    {
        var query = DbSet.Where(p => p.MasterSku == masterSku && p.TenantId == tenantId);

        if (excludeProductId.HasValue)
        {
            query = query.Where(p => p.Id != excludeProductId.Value);
        }

        return !await query.AnyAsync(cancellationToken);
    }

    public override async Task<GlobalProduct?> GetByIdAsync(
        Guid productId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Variants)
            .Include(p => p.MarketplaceCategoryMappings)
            .FirstOrDefaultAsync(
                p => p.Id == productId && p.TenantId == tenantId,
                cancellationToken);
    }

    public new async Task<GlobalProduct> CreateAsync(GlobalProduct product, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(product, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return product;
    }

    public new async Task<GlobalProduct> UpdateAsync(GlobalProduct product, CancellationToken cancellationToken = default)
    {
        product.MarkAsUpdated();
        DbSet.Update(product);
        await Context.SaveChangesAsync(cancellationToken);
        return product;
    }
}

