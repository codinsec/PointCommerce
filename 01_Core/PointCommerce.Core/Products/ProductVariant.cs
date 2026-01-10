namespace PointCommerce.Core.Products;

/// <summary>
/// Represents a product variant (e.g., different color, size combinations).
/// </summary>
public class ProductVariant
{
    /// <summary>
    /// Unique identifier of the variant
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Product identifier this variant belongs to
    /// </summary>
    public required Guid ProductId { get; init; }

    /// <summary>
    /// Variant SKU
    /// </summary>
    public required string Sku { get; set; }

    /// <summary>
    /// Variant barcode
    /// </summary>
    public string? Barcode { get; set; }

    /// <summary>
    /// Attribute values for this variant (e.g., "Color: Red", "Size: XL")
    /// Key: Attribute name, Value: Attribute value
    /// </summary>
    public required Dictionary<string, string> AttributeValues { get; set; } = new();

    /// <summary>
    /// Variant-specific price (if different from base product price)
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// Gets a formatted string of attribute values
    /// </summary>
    public string GetAttributeDisplayString()
    {
        return string.Join(", ", AttributeValues.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
    }
}

