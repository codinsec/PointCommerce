namespace PointCommerce.Core.Finance;

/// <summary>
/// Interface for E-Invoice and E-Archive services.
/// Handles integration with E-Fatura and E-Arşiv systems.
/// </summary>
public interface IEInvoiceService
{
    /// <summary>
    /// Creates an E-Invoice
    /// </summary>
    /// <param name="invoiceData">Invoice data</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created E-Invoice information</returns>
    Task<EInvoiceResult> CreateEInvoiceAsync(
        InvoiceData invoiceData, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates an E-Archive invoice
    /// </summary>
    /// <param name="invoiceData">Invoice data</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created E-Archive invoice information</returns>
    Task<EArchiveResult> CreateEArchiveAsync(
        InvoiceData invoiceData, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets E-Invoice status
    /// </summary>
    /// <param name="invoiceId">Invoice identifier</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Invoice status</returns>
    Task<EInvoiceStatus> GetInvoiceStatusAsync(
        string invoiceId, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Invoice data for E-Invoice/E-Archive creation
/// </summary>
public record InvoiceData
{
    /// <summary>
    /// Invoice number
    /// </summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>
    /// Invoice date
    /// </summary>
    public required DateTime InvoiceDate { get; init; }

    /// <summary>
    /// Customer tax number (VKN/TCKN)
    /// </summary>
    public required string CustomerTaxNumber { get; init; }

    /// <summary>
    /// Customer name
    /// </summary>
    public required string CustomerName { get; init; }

    /// <summary>
    /// Invoice items
    /// </summary>
    public required List<InvoiceItem> Items { get; init; }

    /// <summary>
    /// Total amount (including tax)
    /// </summary>
    public required decimal TotalAmount { get; init; }

    /// <summary>
    /// Tax amount
    /// </summary>
    public required decimal TaxAmount { get; init; }
}

/// <summary>
/// Invoice item
/// </summary>
public record InvoiceItem
{
    /// <summary>
    /// Item name
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Quantity
    /// </summary>
    public required decimal Quantity { get; init; }

    /// <summary>
    /// Unit price
    /// </summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>
    /// Tax rate (e.g., 0.20 for 20%)
    /// </summary>
    public required decimal TaxRate { get; init; }

    /// <summary>
    /// Total amount (quantity * unit price)
    /// </summary>
    public required decimal TotalAmount { get; init; }
}

/// <summary>
/// E-Invoice result
/// </summary>
public record EInvoiceResult
{
    /// <summary>
    /// E-Invoice UUID
    /// </summary>
    public required string InvoiceUUID { get; init; }

    /// <summary>
    /// Invoice number
    /// </summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>
    /// Invoice status
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Invoice PDF URL (if available)
    /// </summary>
    public string? PdfUrl { get; init; }
}

/// <summary>
/// E-Archive result
/// </summary>
public record EArchiveResult
{
    /// <summary>
    /// E-Archive UUID
    /// </summary>
    public required string ArchiveUUID { get; init; }

    /// <summary>
    /// Invoice number
    /// </summary>
    public required string InvoiceNumber { get; init; }

    /// <summary>
    /// Archive status
    /// </summary>
    public required string Status { get; init; }
}

/// <summary>
/// E-Invoice status
/// </summary>
public record EInvoiceStatus
{
    /// <summary>
    /// Invoice UUID
    /// </summary>
    public required string InvoiceUUID { get; init; }

    /// <summary>
    /// Current status
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Status message
    /// </summary>
    public string? Message { get; init; }
}

