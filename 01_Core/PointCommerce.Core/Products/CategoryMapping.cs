namespace PointCommerce.Core.Products;

/// <summary>
/// Represents a category mapping between local category and marketplace category.
/// </summary>
public class CategoryMapping
{
    /// <summary>
    /// Unique identifier of the mapping
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Product identifier
    /// </summary>
    public required Guid ProductId { get; init; }

    /// <summary>
    /// Local category identifier
    /// </summary>
    public required Guid LocalCategoryId { get; init; }

    /// <summary>
    /// Marketplace type (e.g., "Trendyol", "Amazon")
    /// </summary>
    public required string MarketplaceType { get; init; }

    /// <summary>
    /// Marketplace category identifier
    /// </summary>
    public required string MarketplaceCategoryId { get; init; }

    /// <summary>
    /// Marketplace category name
    /// </summary>
    public string? MarketplaceCategoryName { get; set; }

    /// <summary>
    /// Mapping is active
    /// </summary>
    public bool IsActive { get; set; } = true;
}

