using Microsoft.AspNetCore.Mvc;
using PointCommerce.Core.Products;
using PointCommerce.Engine.Tenants;

namespace PointCommerce.API.Controllers.Customer;

/// <summary>
/// Customer API for product management.
/// </summary>
[ApiController]
[Route("api/customer/{tenantSlug}/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _productRepository;
    private readonly TenantContext _tenantContext;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        IProductRepository productRepository,
        TenantContext tenantContext,
        ILogger<ProductsController> logger)
    {
        _productRepository = productRepository;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    /// <summary>
    /// Get all active products for the current tenant
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GlobalProduct>>> GetAll(CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var products = await _productRepository.GetActiveProductsAsync(
            _tenantContext.TenantId!.Value,
            cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<GlobalProduct>> GetById(Guid id, CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var product = await _productRepository.GetByIdAsync(
            id,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    /// <summary>
    /// Get product by master SKU
    /// </summary>
    [HttpGet("sku/{masterSku}")]
    public async Task<ActionResult<GlobalProduct>> GetByMasterSku(
        string masterSku,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var product = await _productRepository.GetByMasterSkuAsync(
            masterSku,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    /// <summary>
    /// Search products by name or SKU
    /// </summary>
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<GlobalProduct>>> Search(
        [FromQuery] string query,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty");
        }

        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var products = await _productRepository.SearchAsync(
            query,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        return Ok(products);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<GlobalProduct>> Create(
        [FromBody] GlobalProduct product,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        // Tenant ID is set via object initializer or constructor
        // Create a new product with tenant ID
        var productToCreate = new GlobalProduct
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId!.Value,
            CreatedAt = DateTime.UtcNow,
            MasterSku = product.MasterSku,
            Barcode = product.Barcode,
            Name = product.Name,
            Description = product.Description,
            Brand = product.Brand,
            BasePrice = product.BasePrice,
            Attributes = product.Attributes,
            Variants = product.Variants,
            LocalCategoryId = product.LocalCategoryId,
            MarketplaceCategoryMappings = product.MarketplaceCategoryMappings,
            Dimensions = product.Dimensions,
            Weight = product.Weight,
            IsActive = product.IsActive
        };

        // Check if master SKU is available
        var isSkuAvailable = await _productRepository.IsMasterSkuAvailableAsync(
            product.MasterSku,
            _tenantContext.TenantId.Value,
            null,
            cancellationToken);

        if (!isSkuAvailable)
        {
            return BadRequest($"Master SKU '{product.MasterSku}' is already in use");
        }

        var createdProduct = await _productRepository.CreateAsync(productToCreate, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<GlobalProduct>> Update(
        Guid id,
        [FromBody] GlobalProduct product,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.IsSet)
        {
            return BadRequest("Tenant context is not set");
        }

        var existingProduct = await _productRepository.GetByIdAsync(
            id,
            _tenantContext.TenantId!.Value,
            cancellationToken);

        if (existingProduct == null)
        {
            return NotFound();
        }

        // Check if master SKU is available (excluding current product)
        if (existingProduct.MasterSku != product.MasterSku)
        {
            var isSkuAvailable = await _productRepository.IsMasterSkuAvailableAsync(
                product.MasterSku,
                _tenantContext.TenantId.Value,
                id,
                cancellationToken);

            if (!isSkuAvailable)
            {
                return BadRequest($"Master SKU '{product.MasterSku}' is already in use");
            }
        }

        // Create updated product with preserved fields
        var productToUpdate = new GlobalProduct
        {
            Id = id,
            TenantId = _tenantContext.TenantId.Value,
            CreatedAt = existingProduct.CreatedAt,
            MasterSku = product.MasterSku,
            Barcode = product.Barcode,
            Name = product.Name,
            Description = product.Description,
            Brand = product.Brand,
            BasePrice = product.BasePrice,
            Attributes = product.Attributes,
            Variants = product.Variants,
            LocalCategoryId = product.LocalCategoryId,
            MarketplaceCategoryMappings = product.MarketplaceCategoryMappings,
            Dimensions = product.Dimensions,
            Weight = product.Weight,
            IsActive = product.IsActive
        };

        var updatedProduct = await _productRepository.UpdateAsync(productToUpdate, cancellationToken);
        return Ok(updatedProduct);
    }
}

