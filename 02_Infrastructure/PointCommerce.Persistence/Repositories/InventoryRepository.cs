using Microsoft.EntityFrameworkCore;
using PointCommerce.Core.Inventory;
using PointCommerce.Persistence.Data;

namespace PointCommerce.Persistence.Repositories;

/// <summary>
/// Repository implementation for inventory management.
/// </summary>
public class InventoryRepository : IInventoryRepository
{
    private readonly ApplicationDbContext _context;

    public InventoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> GetStockQuantityAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        // Calculate stock from StockUpdates
        var totalStock = await _context.StockUpdates
            .Where(su => su.Sku == sku 
                         && su.WarehouseId == warehouseId 
                         && su.TenantId == tenantId
                         && su.OperationType == StockOperationType.Increase)
            .SumAsync(su => (int?)su.Quantity, cancellationToken) ?? 0;

        var totalDecrease = await _context.StockUpdates
            .Where(su => su.Sku == sku 
                         && su.WarehouseId == warehouseId 
                         && su.TenantId == tenantId
                         && su.OperationType == StockOperationType.Decrease)
            .SumAsync(su => (int?)su.Quantity, cancellationToken) ?? 0;

        return totalStock - totalDecrease;
    }

    public async Task<int> GetAvailableStockAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        var totalStock = await GetStockQuantityAsync(sku, warehouseId, tenantId, cancellationToken);
        var reservedStock = await GetReservedStockAsync(sku, warehouseId, tenantId, cancellationToken);
        
        return totalStock - reservedStock;
    }

    public async Task<int> GetReservedStockAsync(
        string sku, 
        Guid warehouseId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.StockReservations
            .Where(sr => sr.Sku == sku 
                         && sr.WarehouseId == warehouseId 
                         && sr.TenantId == tenantId
                         && sr.Status == ReservationStatus.Active)
            .SumAsync(sr => (int?)sr.ReservedQuantity, cancellationToken) ?? 0;
    }

    public async Task<StockUpdate> CreateStockUpdateAsync(
        StockUpdate stockUpdate, 
        CancellationToken cancellationToken = default)
    {
        await _context.StockUpdates.AddAsync(stockUpdate, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return stockUpdate;
    }

    public async Task<StockReservation> CreateReservationAsync(
        StockReservation reservation, 
        CancellationToken cancellationToken = default)
    {
        await _context.StockReservations.AddAsync(reservation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return reservation;
    }

    public async Task<IReadOnlyList<StockReservation>> GetReservationsByOrderAsync(
        Guid orderId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.StockReservations
            .Where(sr => sr.OrderId == orderId && sr.TenantId == tenantId)
            .ToListAsync(cancellationToken);
    }

    public async Task<StockReservation> ReleaseReservationAsync(
        Guid reservationId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        var reservation = await _context.StockReservations
            .FirstOrDefaultAsync(
                sr => sr.Id == reservationId && sr.TenantId == tenantId,
                cancellationToken);

        if (reservation == null)
            throw new InvalidOperationException($"Reservation {reservationId} not found.");

        reservation.Status = ReservationStatus.Released;
        reservation.MarkAsUpdated();
        
        await _context.SaveChangesAsync(cancellationToken);
        return reservation;
    }

    public async Task<bool> IsStockAvailableAsync(
        string sku, 
        Guid warehouseId, 
        int quantity, 
        Guid tenantId, 
        CancellationToken cancellationToken = default)
    {
        var availableStock = await GetAvailableStockAsync(sku, warehouseId, tenantId, cancellationToken);
        return availableStock >= quantity;
    }
}

