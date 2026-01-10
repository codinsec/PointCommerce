namespace PointCommerce.Core.Exceptions;

/// <summary>
/// Exception thrown when insufficient stock is available.
/// </summary>
public class StockInsufficientException : DomainException
{
    /// <summary>
    /// Product SKU
    /// </summary>
    public string Sku { get; }

    /// <summary>
    /// Required quantity
    /// </summary>
    public int RequiredQuantity { get; }

    /// <summary>
    /// Available quantity
    /// </summary>
    public int AvailableQuantity { get; }

    public StockInsufficientException(string sku, int requiredQuantity, int availableQuantity) 
        : base(
            "STOCK_INSUFFICIENT", 
            $"Insufficient stock for SKU {sku}. Required: {requiredQuantity}, Available: {availableQuantity}")
    {
        Sku = sku;
        RequiredQuantity = requiredQuantity;
        AvailableQuantity = availableQuantity;
    }
}

