namespace PointCommerce.Core.AI;

/// <summary>
/// Interface for AI content generation services.
/// Used for automatic product description and SEO title generation.
/// </summary>
public interface IAIContentService
{
    /// <summary>
    /// Generates product description using AI
    /// </summary>
    /// <param name="productName">Product name</param>
    /// <param name="attributes">Product attributes</param>
    /// <param name="language">Target language code (e.g., "en", "tr")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated product description</returns>
    Task<string> GenerateProductDescriptionAsync(
        string productName, 
        Dictionary<string, string> attributes, 
        string language = "en", 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates SEO-optimized product title
    /// </summary>
    /// <param name="productName">Product name</param>
    /// <param name="category">Product category</param>
    /// <param name="language">Target language code</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Generated SEO title</returns>
    Task<string> GenerateSEOTitleAsync(
        string productName, 
        string category, 
        string language = "en", 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates product keywords for SEO
    /// </summary>
    /// <param name="productName">Product name</param>
    /// <param name="attributes">Product attributes</param>
    /// <param name="language">Target language code</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of generated keywords</returns>
    Task<IReadOnlyList<string>> GenerateKeywordsAsync(
        string productName, 
        Dictionary<string, string> attributes, 
        string language = "en", 
        CancellationToken cancellationToken = default);
}

