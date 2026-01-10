using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Core.Orders;

/// <summary>
/// Customer information for an order.
/// Value object containing customer details.
/// </summary>
public record CustomerInfo
{
    /// <summary>
    /// Customer full name
    /// </summary>
    public required string FullName { get; init; }

    /// <summary>
    /// Customer email address
    /// </summary>
    public required Email Email { get; init; }

    /// <summary>
    /// Customer phone number
    /// </summary>
    public PhoneNumber? PhoneNumber { get; init; }

    /// <summary>
    /// Shipping address
    /// </summary>
    public required Address ShippingAddress { get; init; }

    /// <summary>
    /// Billing address (if different from shipping)
    /// </summary>
    public Address? BillingAddress { get; init; }
}

