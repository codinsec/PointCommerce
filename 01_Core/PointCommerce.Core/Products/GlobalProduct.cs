using PointCommerce.Core.Common;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Core.Products;

/// <summary>
/// Global product model that is marketplace-agnostic.
/// This is the master product catalog used across all channels.
/// </summary>
public class GlobalProduct : BaseEntity
{
    /// <summary>
    /// Master SKU (unique identifier across all channels)
    /// </summary>
    public required string MasterSku { get; set; }

    /// <summary>
    /// Product barcode (EAN, UPC, etc.)
    /// </summary>
    public string? Barcode { get; set; }

    /// <summary>
    /// Product name
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Product description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Brand name
    /// </summary>
    public string? Brand { get; set; }

    /// <summary>
    /// Base price (default price for the product)
    /// </summary>
    public required Money BasePrice { get; set; }

    /// <summary>
    /// Dynamic attributes (marketplace-specific fields)
    /// Key: Attribute name, Value: Attribute value
    /// Example: "Material": "Cotton", "Fit": "Regular"
    /// </summary>
    public Dictionary<string, string> Attributes { get; set; } = new();

    /// <summary>
    /// Product variants (different colors, sizes, etc.)
    /// </summary>
    public List<ProductVariant> Variants { get; set; } = new();

    /// <summary>
    /// Local category identifier
    /// </summary>
    public Guid? LocalCategoryId { get; set; }

    /// <summary>
    /// Category mappings for different marketplaces
    /// </summary>
    public List<CategoryMapping> MarketplaceCategoryMappings { get; set; } = new();

    /// <summary>
    /// Product dimensions (for shipping calculation)
    /// </summary>
    public Dimensions? Dimensions { get; set; }

    /// <summary>
    /// Product weight (kg)
    /// </summary>
    public decimal? Weight { get; set; }

    /// <summary>
    /// Product is active and available for sale
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets a variant by SKU
    /// </summary>
    public ProductVariant? GetVariantBySku(string sku)
    {
        return Variants.FirstOrDefault(v => v.Sku == sku);
    }

    /// <summary>
    /// Gets category mapping for a specific marketplace
    /// </summary>
    public CategoryMapping? GetCategoryMapping(string marketplaceType)
    {
        return MarketplaceCategoryMappings
            .FirstOrDefault(m => m.MarketplaceType == marketplaceType && m.IsActive);
    }

    /// <summary>
    /// Validates the product
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when product validation fails</exception>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MasterSku))
            throw new InvalidOperationException("Master SKU is required.");

        if (string.IsNullOrWhiteSpace(Name))
            throw new InvalidOperationException("Product name is required.");

        if (BasePrice.Amount <= 0)
            throw new InvalidOperationException("Base price must be greater than zero.");
    }
}

