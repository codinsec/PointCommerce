using PointCommerce.Core.Common.ValueObjects;
using GlobalOrder = PointCommerce.Core.Orders.GlobalOrder;

namespace PointCommerce.Core.Shipping;

/// <summary>
/// Interface for shipping provider plugins.
/// Each shipping company (Aras Kargo, etc.) implements this interface.
/// </summary>
public interface IShippingProvider
{
    /// <summary>
    /// Gets the shipping provider identifier (e.g., "ArasKargo", "YurticiKargo")
    /// </summary>
    string ProviderId { get; }

    /// <summary>
    /// Gets the shipping provider name
    /// </summary>
    string ProviderName { get; }

    /// <summary>
    /// Creates a shipment for an order
    /// </summary>
    /// <param name="order">Order to ship</param>
    /// <param name="shippingAddress">Shipping address</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Shipment information including tracking number</returns>
    Task<ShipmentInfo> CreateShipmentAsync(
        GlobalOrder order, 
        Address shippingAddress, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets shipment tracking information
    /// </summary>
    /// <param name="trackingNumber">Tracking number</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Shipment tracking information</returns>
    Task<ShipmentTrackingInfo> GetTrackingInfoAsync(
        string trackingNumber, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Calculates shipping cost for an order
    /// </summary>
    /// <param name="order">Order to calculate shipping for</param>
    /// <param name="shippingAddress">Shipping address</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Shipping cost</returns>
    Task<Money> CalculateShippingCostAsync(
        GlobalOrder order, 
        Address shippingAddress, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a shipment
    /// </summary>
    /// <param name="trackingNumber">Tracking number</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if cancellation was successful</returns>
    Task<bool> CancelShipmentAsync(
        string trackingNumber, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates shipping label (ZPL, PDF, etc.)
    /// </summary>
    /// <param name="trackingNumber">Tracking number</param>
    /// <param name="tenantId">Tenant identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Shipping label data (format depends on provider)</returns>
    Task<ShippingLabel> GenerateLabelAsync(
        string trackingNumber, 
        Guid tenantId, 
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Shipment information returned after creating a shipment
/// </summary>
public record ShipmentInfo
{
    /// <summary>
    /// Tracking number
    /// </summary>
    public required string TrackingNumber { get; init; }

    /// <summary>
    /// Shipping cost
    /// </summary>
    public required Money ShippingCost { get; init; }

    /// <summary>
    /// Estimated delivery date
    /// </summary>
    public DateTime? EstimatedDeliveryDate { get; init; }

    /// <summary>
    /// Additional shipment details
    /// </summary>
    public Dictionary<string, string>? AdditionalInfo { get; init; }
}

/// <summary>
/// Shipment tracking information
/// </summary>
public record ShipmentTrackingInfo
{
    /// <summary>
    /// Tracking number
    /// </summary>
    public required string TrackingNumber { get; init; }

    /// <summary>
    /// Current shipment status
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Current location
    /// </summary>
    public string? CurrentLocation { get; init; }

    /// <summary>
    /// Tracking events/history
    /// </summary>
    public List<TrackingEvent> Events { get; init; } = new();

    /// <summary>
    /// Estimated delivery date
    /// </summary>
    public DateTime? EstimatedDeliveryDate { get; init; }
}

/// <summary>
/// Tracking event
/// </summary>
public record TrackingEvent
{
    /// <summary>
    /// Event date and time
    /// </summary>
    public required DateTime EventDate { get; init; }

    /// <summary>
    /// Event description
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Event location
    /// </summary>
    public string? Location { get; init; }
}

/// <summary>
/// Shipping label information
/// </summary>
public record ShippingLabel
{
    /// <summary>
    /// Label format (ZPL, PDF, PNG, etc.)
    /// </summary>
    public required string Format { get; init; }

    /// <summary>
    /// Label data (base64 encoded or raw bytes)
    /// </summary>
    public required byte[] Data { get; init; }

    /// <summary>
    /// Label file name
    /// </summary>
    public string? FileName { get; init; }
}

