namespace PointCommerce.Core.Products;

/// <summary>
/// Repository interface for product management operations.
/// Implementation will be in Infrastructure layer.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Gets a product by its unique identifier
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product if found, null otherwise</returns>
    Task<GlobalProduct?> GetByIdAsync(Guid productId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a product by master SKU
    /// </summary>
    /// <param name="masterSku">Master SKU</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product if found, null otherwise</returns>
    Task<GlobalProduct?> GetByMasterSkuAsync(string masterSku, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a product by barcode
    /// </summary>
    /// <param name="barcode">Product barcode</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product if found, null otherwise</returns>
    Task<GlobalProduct?> GetByBarcodeAsync(string barcode, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products by category
    /// </summary>
    /// <param name="categoryId">Category identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of products in the category</returns>
    Task<IReadOnlyList<GlobalProduct>> GetByCategoryAsync(Guid categoryId, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets active products
    /// </summary>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of active products</returns>
    Task<IReadOnlyList<GlobalProduct>> GetActiveProductsAsync(Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches products by name or SKU
    /// </summary>
    /// <param name="searchTerm">Search term</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of matching products</returns>
    Task<IReadOnlyList<GlobalProduct>> SearchAsync(string searchTerm, Guid tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new product
    /// </summary>
    /// <param name="product">Product entity to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created product</returns>
    Task<GlobalProduct> CreateAsync(GlobalProduct product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product
    /// </summary>
    /// <param name="product">Product entity to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated product</returns>
    Task<GlobalProduct> UpdateAsync(GlobalProduct product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a master SKU already exists
    /// </summary>
    /// <param name="masterSku">Master SKU to check</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="excludeProductId">Product ID to exclude from check (for updates)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if SKU is available, false otherwise</returns>
    Task<bool> IsMasterSkuAvailableAsync(
        string masterSku, 
        Guid tenantId, 
        Guid? excludeProductId = null, 
        CancellationToken cancellationToken = default);
}

