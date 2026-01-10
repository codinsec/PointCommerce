using Microsoft.AspNetCore.Mvc;
using PointCommerce.Core.Tenants;

namespace PointCommerce.API.Controllers.Admin;

/// <summary>
/// Admin API for tenant management.
/// </summary>
[ApiController]
[Route("api/admin/[controller]")]
public class TenantsController : ControllerBase
{
    private readonly ITenantRepository _tenantRepository;
    private readonly ILogger<TenantsController> _logger;

    public TenantsController(
        ITenantRepository tenantRepository,
        ILogger<TenantsController> logger)
    {
        _tenantRepository = tenantRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get all active tenants
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tenant>>> GetAll(CancellationToken cancellationToken)
    {
        // TODO: Implement pagination and filtering
        var tenants = await _tenantRepository.GetActiveTenantsAsync(cancellationToken);
        return Ok(tenants);
    }

    /// <summary>
    /// Get tenant by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Tenant>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken);
        if (tenant == null)
        {
            return NotFound();
        }
        return Ok(tenant);
    }

    /// <summary>
    /// Create a new tenant
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Tenant>> Create([FromBody] CreateTenantRequest request, CancellationToken cancellationToken)
    {
        // TODO: Implement tenant creation with schema creation
        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(), // This should be the same as Id for the first tenant
            Name = request.Name,
            Slug = request.Slug,
            SchemaName = $"tenant_{request.Slug}",
            Status = TenantStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _tenantRepository.CreateAsync(tenant, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = tenant.Id }, tenant);
    }

    /// <summary>
    /// Update tenant
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Tenant>> Update(Guid id, [FromBody] UpdateTenantRequest request, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken);
        if (tenant == null)
        {
            return NotFound();
        }

        // TODO: Update tenant properties
        tenant.MarkAsUpdated();
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
        return Ok(tenant);
    }

    /// <summary>
    /// Delete tenant
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var tenant = await _tenantRepository.GetByIdAsync(id, cancellationToken);
        if (tenant == null)
        {
            return NotFound();
        }

        // Soft delete
        tenant.IsDeleted = true;
        tenant.MarkAsUpdated();
        await _tenantRepository.UpdateAsync(tenant, cancellationToken);
        return NoContent();
    }
}

public record CreateTenantRequest(string Name, string Slug, string SubscriptionPlan);
public record UpdateTenantRequest(string? Name, string? Slug, string? SubscriptionPlan);

