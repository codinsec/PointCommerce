using Microsoft.AspNetCore.Mvc;
using PointCommerce.Core.Inventory;
using PointCommerce.Engine.Tenants;

namespace PointCommerce.API.Controllers.Customer;

/// <summary>
/// Customer API for inventory management.
/// </summary>
[ApiController]
[Route("api/customer/{tenantSlug}/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryRepository _inventoryRepository;
    private readonly TenantContext _tenantContext;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(
        IInventoryRepository inventoryRepository,
        TenantContext tenantContext,
        ILogger<InventoryController> logger)
    {
        _inventoryRepository = inventoryRepository;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get current stock quantity for a SKU in a warehouse
    /// </summary>
    [HttpGet("stock/{sku}/{warehouseId}")]
    public async Task<ActionResult<StockInfoResponse>> GetStock(
        string sku,
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var totalStock = await _inventoryRepository.GetStockQuantityAsync(
            sku,
            warehouseId,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        var reservedStock = await _inventoryRepository.GetReservedStockAsync(
            sku,
            warehouseId,
            _tenantContext.TenantId.Value,
            cancellationToken);

        var availableStock = await _inventoryRepository.GetAvailableStockAsync(
            sku,
            warehouseId,
            _tenantContext.TenantId.Value,
            cancellationToken);

        return Ok(new StockInfoResponse
        {
            Sku = sku,
            WarehouseId = warehouseId,
            TotalStock = totalStock,
            ReservedStock = reservedStock,
            AvailableStock = availableStock
        });
    }

    /// <summary>
    /// Check if sufficient stock is available
    /// </summary>
    [HttpGet("stock/{sku}/{warehouseId}/check")]
    public async Task<ActionResult<StockAvailabilityResponse>> CheckStockAvailability(
        string sku,
        Guid warehouseId,
        [FromQuery] int quantity,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        if (quantity <= 0)
        {
            return BadRequest("Quantity must be greater than zero");
        }

        var isAvailable = await _inventoryRepository.IsStockAvailableAsync(
            sku,
            warehouseId,
            quantity,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        return Ok(new StockAvailabilityResponse
        {
            Sku = sku,
            WarehouseId = warehouseId,
            RequiredQuantity = quantity,
            IsAvailable = isAvailable
        });
    }

    /// <summary>
    /// Create a stock update
    /// </summary>
    [HttpPost("stock-updates")]
    public async Task<ActionResult<StockUpdate>> CreateStockUpdate(
        [FromBody] CreateStockUpdateRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var stockUpdate = new StockUpdate
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId!.Value,
            CreatedAt = DateTime.UtcNow,
            Sku = request.Sku,
            WarehouseId = request.WarehouseId,
            Quantity = request.Quantity,
            OperationType = request.OperationType,
            ReferenceId = request.ReferenceId
        };

        var created = await _inventoryRepository.CreateStockUpdateAsync(stockUpdate, cancellationToken);
        return CreatedAtAction(nameof(GetStock), new { sku = created.Sku, warehouseId = created.WarehouseId }, created);
    }

    /// <summary>
    /// Create a stock reservation
    /// </summary>
    [HttpPost("reservations")]
    public async Task<ActionResult<StockReservation>> CreateReservation(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        // Check if stock is available
        var isAvailable = await _inventoryRepository.IsStockAvailableAsync(
            request.Sku,
            request.WarehouseId,
            request.Quantity,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        if (!isAvailable)
        {
            return BadRequest("Insufficient stock available");
        }

        var reservation = new StockReservation
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId.Value,
            CreatedAt = DateTime.UtcNow,
            Sku = request.Sku,
            WarehouseId = request.WarehouseId,
            ReservedQuantity = request.Quantity,
            OrderId = request.OrderId,
            Status = ReservationStatus.Active,
            ExpiresAt = request.ExpiresAt
        };

        var created = await _inventoryRepository.CreateReservationAsync(reservation, cancellationToken);
        return CreatedAtAction(nameof(GetStock), new { sku = created.Sku, warehouseId = created.WarehouseId }, created);
    }

    /// <summary>
    /// Get reservations for an order
    /// </summary>
    [HttpGet("reservations/order/{orderId}")]
    public async Task<ActionResult<IEnumerable<StockReservation>>> GetReservationsByOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var reservations = await _inventoryRepository.GetReservationsByOrderAsync(
            orderId,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        return Ok(reservations);
    }

    /// <summary>
    /// Release a stock reservation
    /// </summary>
    [HttpPost("reservations/{reservationId}/release")]
    public async Task<ActionResult<StockReservation>> ReleaseReservation(
        Guid reservationId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        try
        {
            var reservation = await _inventoryRepository.ReleaseReservationAsync(
                reservationId,
                _tenantContext.TenantId!.Value,
                cancellationToken);

            return Ok(reservation);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}

public record StockInfoResponse
{
    public required string Sku { get; init; }
    public required Guid WarehouseId { get; init; }
    public int TotalStock { get; init; }
    public int ReservedStock { get; init; }
    public int AvailableStock { get; init; }
}

public record StockAvailabilityResponse
{
    public required string Sku { get; init; }
    public required Guid WarehouseId { get; init; }
    public int RequiredQuantity { get; init; }
    public bool IsAvailable { get; init; }
}

public record CreateStockUpdateRequest
{
    public required string Sku { get; init; }
    public required Guid WarehouseId { get; init; }
    public required int Quantity { get; init; }
    public required StockOperationType OperationType { get; init; }
    public Guid? ReferenceId { get; init; }
}

public record CreateReservationRequest
{
    public required string Sku { get; init; }
    public required Guid WarehouseId { get; init; }
    public required int Quantity { get; init; }
    public required Guid OrderId { get; init; }
    public DateTime? ExpiresAt { get; init; }
}

