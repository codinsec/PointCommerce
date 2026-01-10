namespace PointCommerce.Core.Finance;

/// <summary>
/// Interface for profitability analysis services.
/// Calculates net profit after shipping, commission, and advertising costs.
/// </summary>
public interface IProfitabilityService
{
    /// <summary>
    /// Calculates profitability for an order
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Profitability analysis</returns>
    Task<ProfitabilityAnalysis> CalculateOrderProfitabilityAsync(
        Guid orderId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates profitability for a product
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product profitability analysis</returns>
    Task<ProductProfitabilityAnalysis> CalculateProductProfitabilityAsync(
        Guid productId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets profitability report for a date range
    /// </summary>
    /// <param name="startDate">Start date</param>
    /// <param name="endDate">End date</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Profitability report</returns>
    Task<ProfitabilityReport> GetProfitabilityReportAsync(
        DateTime startDate, 
        DateTime endDate, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Profitability analysis for an order
/// </summary>
public record ProfitabilityAnalysis
{
    /// <summary>
    /// Order identifier
    /// </summary>
    public required Guid OrderId { get; init; }

    /// <summary>
    /// Revenue (order total)
    /// </summary>
    public required decimal Revenue { get; init; }

    /// <summary>
    /// Product cost
    /// </summary>
    public required decimal ProductCost { get; init; }

    /// <summary>
    /// Shipping cost
    /// </summary>
    public required decimal ShippingCost { get; init; }

    /// <summary>
    /// Marketplace commission
    /// </summary>
    public required decimal Commission { get; init; }

    /// <summary>
    /// Advertising cost (if applicable)
    /// </summary>
    public decimal AdvertisingCost { get; init; }

    /// <summary>
    /// Gross profit (revenue - product cost)
    /// </summary>
    public required decimal GrossProfit { get; init; }

    /// <summary>
    /// Net profit (revenue - all costs)
    /// </summary>
    public required decimal NetProfit { get; init; }

    /// <summary>
    /// Profit margin percentage
    /// </summary>
    public required decimal ProfitMargin { get; init; }
}

/// <summary>
/// Product profitability analysis
/// </summary>
public record ProductProfitabilityAnalysis
{
    /// <summary>
    /// Product identifier
    /// </summary>
    public required Guid ProductId { get; init; }

    /// <summary>
    /// Product SKU
    /// </summary>
    public required string Sku { get; init; }

    /// <summary>
    /// Total revenue from this product
    /// </summary>
    public required decimal TotalRevenue { get; init; }

    /// <summary>
    /// Total product cost
    /// </summary>
    public required decimal TotalCost { get; init; }

    /// <summary>
    /// Total net profit
    /// </summary>
    public required decimal TotalNetProfit { get; init; }

    /// <summary>
    /// Average profit margin
    /// </summary>
    public required decimal AverageProfitMargin { get; init; }

    /// <summary>
    /// Number of units sold
    /// </summary>
    public required int UnitsSold { get; init; }
}

/// <summary>
/// Profitability report for a period
/// </summary>
public record ProfitabilityReport
{
    /// <summary>
    /// Start date
    /// </summary>
    public required DateTime StartDate { get; init; }

    /// <summary>
    /// End date
    /// </summary>
    public required DateTime EndDate { get; init; }

    /// <summary>
    /// Total revenue
    /// </summary>
    public required decimal TotalRevenue { get; init; }

    /// <summary>
    /// Total costs
    /// </summary>
    public required decimal TotalCosts { get; init; }

    /// <summary>
    /// Total net profit
    /// </summary>
    public required decimal TotalNetProfit { get; init; }

    /// <summary>
    /// Overall profit margin
    /// </summary>
    public required decimal OverallProfitMargin { get; init; }

    /// <summary>
    /// Breakdown by marketplace
    /// </summary>
    public Dictionary<string, ProfitabilityAnalysis> ByMarketplace { get; init; } = new();

    /// <summary>
    /// Breakdown by product category
    /// </summary>
    public Dictionary<string, decimal> ByCategory { get; init; } = new();
}

