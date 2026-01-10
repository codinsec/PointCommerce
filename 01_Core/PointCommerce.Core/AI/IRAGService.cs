namespace PointCommerce.Core.AI;

/// <summary>
/// Interface for RAG (Retrieval Augmented Generation) services.
/// Used for "Ask Your Data" functionality - natural language queries on sales data.
/// </summary>
public interface IRAGService
{
    /// <summary>
    /// Answers a natural language question about tenant's data
    /// </summary>
    /// <param name="question">Natural language question</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="context">Additional context (e.g., date range, filters)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Answer to the question</returns>
    Task<RAGResponse> AskQuestionAsync(
        string question, 
        Guid tenantId, 
        RAGContext? context = null, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets suggested questions based on available data
    /// </summary>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of suggested questions</returns>
    Task<IReadOnlyList<string>> GetSuggestedQuestionsAsync(
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// RAG response containing answer and sources
/// </summary>
public record RAGResponse
{
    /// <summary>
    /// Answer to the question
    /// </summary>
    public required string Answer { get; init; }

    /// <summary>
    /// Confidence score (0-1)
    /// </summary>
    public required double Confidence { get; init; }

    /// <summary>
    /// Data sources used to generate the answer
    /// </summary>
    public List<string> Sources { get; init; } = new();

    /// <summary>
    /// Supporting data or statistics
    /// </summary>
    public Dictionary<string, object>? SupportingData { get; init; }
}

/// <summary>
/// RAG context for query filtering
/// </summary>
public record RAGContext
{
    /// <summary>
    /// Start date for data filtering
    /// </summary>
    public DateTime? StartDate { get; init; }

    /// <summary>
    /// End date for data filtering
    /// </summary>
    public DateTime? EndDate { get; init; }

    /// <summary>
    /// Marketplace filter
    /// </summary>
    public string? MarketplaceType { get; init; }

    /// <summary>
    /// Additional filters
    /// </summary>
    public Dictionary<string, object>? Filters { get; init; }
}

