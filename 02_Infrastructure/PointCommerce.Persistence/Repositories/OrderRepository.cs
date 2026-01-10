using Microsoft.EntityFrameworkCore;
using PointCommerce.Core.Orders;
using PointCommerce.Persistence.Data;

namespace PointCommerce.Persistence.Repositories;

/// <summary>
/// Repository implementation for order management.
/// </summary>
public class OrderRepository : BaseRepository<GlobalOrder>, IOrderRepository
{
    public OrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<GlobalOrder?> GetByExternalOrderIdAsync(
        string externalOrderId, 
        string marketplaceType, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.ExternalOrderId == externalOrderId 
                     && o.MarketplaceType == marketplaceType 
                     && o.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<GlobalOrder?> GetByOrderNumberAsync(
        string orderNumber, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.OrderNumber == orderNumber && o.TenantId == tenantId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<GlobalOrder>> GetByStatusAsync(
        OrderStatus status, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Items)
            .Where(o => o.Status == status && o.TenantId == tenantId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<GlobalOrder>> GetByDateRangeAsync(
        DateTime startDate, 
        DateTime endDate, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Items)
            .Where(o => o.OrderDate >= startDate 
                        && o.OrderDate <= endDate 
                        && o.TenantId == tenantId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByExternalOrderIdAsync(
        string externalOrderId, 
        string marketplaceType, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .AnyAsync(
                o => o.ExternalOrderId == externalOrderId 
                     && o.MarketplaceType == marketplaceType 
                     && o.TenantId == tenantId,
                cancellationToken);
    }

    public override async Task<GlobalOrder?> GetByIdAsync(
        Guid orderId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(o => o.Items)
            .FirstOrDefaultAsync(
                o => o.Id == orderId && o.TenantId == tenantId,
                cancellationToken);
    }

    public new async Task<GlobalOrder> CreateAsync(GlobalOrder order, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(order, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);
        return order;
    }

    public new async Task<GlobalOrder> UpdateAsync(GlobalOrder order, CancellationToken cancellationToken = default)
    {
        order.MarkAsUpdated();
        DbSet.Update(order);
        await Context.SaveChangesAsync(cancellationToken);
        return order;
    }
}

