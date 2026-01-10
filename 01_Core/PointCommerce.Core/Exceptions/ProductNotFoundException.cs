namespace PointCommerce.Core.Exceptions;

/// <summary>
/// Exception thrown when a product is not found.
/// </summary>
public class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(Guid productId) 
        : base("PRODUCT_NOT_FOUND", $"Product with ID {productId} was not found.")
    {
    }

    public ProductNotFoundException(string sku) 
        : base("PRODUCT_NOT_FOUND", $"Product with SKU {sku} was not found.")
    {
    }
}

