namespace PointCommerce.Core.AI;

/// <summary>
/// Interface for image recognition services.
/// Used for automatic category and attribute assignment from product images.
/// </summary>
public interface IImageRecognitionService
{
    /// <summary>
    /// Recognizes product category from image
    /// </summary>
    /// <param name="imageData">Image data (bytes)</param>
    /// <param name="imageFormat">Image format (jpg, png, etc.)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Detected category information</returns>
    Task<CategoryRecognitionResult> RecognizeCategoryAsync(
        byte[] imageData, 
        string imageFormat, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Recognizes product attributes from image
    /// </summary>
    /// <param name="imageData">Image data (bytes)</param>
    /// <param name="imageFormat">Image format</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Detected attributes (e.g., Color, Material, Style)</returns>
    Task<Dictionary<string, string>> RecognizeAttributesAsync(
        byte[] imageData, 
        string imageFormat, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Analyzes multiple images and returns comprehensive product information
    /// </summary>
    /// <param name="images">List of image data</param>
    /// <param name="imageFormat">Image format</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Comprehensive product analysis</returns>
    Task<ProductImageAnalysis> AnalyzeProductImagesAsync(
        IReadOnlyList<byte[]> images, 
        string imageFormat, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Category recognition result
/// </summary>
public record CategoryRecognitionResult
{
    /// <summary>
    /// Detected category name
    /// </summary>
    public required string CategoryName { get; init; }

    /// <summary>
    /// Confidence score (0-1)
    /// </summary>
    public required double Confidence { get; init; }

    /// <summary>
    /// Alternative category suggestions
    /// </summary>
    public List<string> AlternativeCategories { get; init; } = new();
}

/// <summary>
/// Product image analysis result
/// </summary>
public record ProductImageAnalysis
{
    /// <summary>
    /// Detected category
    /// </summary>
    public CategoryRecognitionResult? Category { get; init; }

    /// <summary>
    /// Detected attributes
    /// </summary>
    public Dictionary<string, string> Attributes { get; init; } = new();

    /// <summary>
    /// Detected brand (if applicable)
    /// </summary>
    public string? Brand { get; init; }

    /// <summary>
    /// Detected color
    /// </summary>
    public string? Color { get; init; }

    /// <summary>
    /// Detected material
    /// </summary>
    public string? Material { get; init; }
}

