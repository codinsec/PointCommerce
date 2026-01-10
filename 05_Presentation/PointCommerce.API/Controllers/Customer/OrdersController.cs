using Microsoft.AspNetCore.Mvc;
using PointCommerce.Core.Orders;
using PointCommerce.Engine.Plugins;
using PointCommerce.Engine.Tenants;

namespace PointCommerce.API.Controllers.Customer;

/// <summary>
/// Customer API for order management.
/// </summary>
[ApiController]
[Route("api/customer/{tenantSlug}/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IDispatcher _dispatcher;
    private readonly TenantContext _tenantContext;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderRepository orderRepository,
        IDispatcher dispatcher,
        TenantContext tenantContext,
        ILogger<OrdersController> logger)
    {
        _orderRepository = orderRepository;
        _dispatcher = dispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all orders for the current tenant
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GlobalOrder>>> GetAll(
        [FromQuery] OrderStatus? status,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var tenantId = _tenantContext.TenantId!.Value;

        // TODO: Implement pagination and filtering
        IReadOnlyList<GlobalOrder> orders;
        
        if (status.HasValue)
        {
            orders = await _orderRepository.GetByStatusAsync(status.Value, tenantId, cancellationToken);
        }
        else if (startDate.HasValue && endDate.HasValue)
        {
            orders = await _orderRepository.GetByDateRangeAsync(startDate.Value, endDate.Value, tenantId, cancellationToken);
        }
        else
        {
            // Get all orders (by date range - last 30 days)
            var defaultStartDate = DateTime.UtcNow.AddDays(-30);
            var defaultEndDate = DateTime.UtcNow;
            orders = await _orderRepository.GetByDateRangeAsync(defaultStartDate, defaultEndDate, tenantId, cancellationToken);
        }

        return Ok(orders);
    }

    /// <summary>
    /// Get order by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GlobalOrder>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var order = await _orderRepository.GetByIdAsync(id, _tenantContext.TenantId!.Value, cancellationToken);
        if (order == null)
        {
            return NotFound();
        }
        return Ok(order);
    }

    /// <summary>
    /// Sync order from marketplace
    /// </summary>
    [HttpPost("sync/{marketplaceType}/{externalOrderId}")]
    public async Task<ActionResult<GlobalOrder>> SyncOrder(
        string marketplaceType,
        string externalOrderId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var connector = _dispatcher.GetMarketplaceConnector(marketplaceType);
        if (connector == null)
        {
            return BadRequest($"Marketplace connector not found: {marketplaceType}");
        }

        try
        {
            var order = await connector.GetOrderAsync(externalOrderId, _tenantContext.TenantId!.Value, cancellationToken);
            
            // Check if order already exists
            var existingOrder = await _orderRepository.GetByExternalOrderIdAsync(
                externalOrderId,
                marketplaceType,
                _tenantContext.TenantId.Value,
                cancellationToken);

            if (existingOrder != null)
            {
                // Update existing order
                existingOrder.Status = order.Status;
                existingOrder.MarkAsUpdated();
                await _orderRepository.UpdateAsync(existingOrder, cancellationToken);
                return Ok(existingOrder);
            }

            // Create new order
            await _orderRepository.CreateAsync(order, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing order from {MarketplaceType}", marketplaceType);
            return StatusCode(500, "Error syncing order");
        }
    }

    /// <summary>
    /// Update order status
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<GlobalOrder>> UpdateStatus(
        Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var order = await _orderRepository.GetByIdAsync(id, _tenantContext.TenantId!.Value, cancellationToken);
        if (order == null)
        {
            return NotFound();
        }

        // Update status
        order.Status = request.Status;
        order.MarkAsUpdated();

        // If marketplace connector exists, update status on marketplace
        if (!string.IsNullOrWhiteSpace(order.MarketplaceType))
        {
            var connector = _dispatcher.GetMarketplaceConnector(order.MarketplaceType);
            if (connector != null)
            {
                await connector.UpdateOrderStatusAsync(
                    order.ExternalOrderId,
                    request.Status,
                    request.TrackingNumber,
                    _tenantContext.TenantId!.Value,
                    cancellationToken);
            }
        }

        await _orderRepository.UpdateAsync(order, cancellationToken);
        return Ok(order);
    }
}

public record UpdateOrderStatusRequest(OrderStatus Status, string? TrackingNumber);

