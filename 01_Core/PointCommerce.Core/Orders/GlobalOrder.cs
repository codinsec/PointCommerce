using PointCommerce.Core.Common;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Core.Orders;

/// <summary>
/// Global order model that is marketplace-agnostic.
/// This is the normalized order format used throughout the system.
/// </summary>
public class GlobalOrder : BaseEntity
{
    /// <summary>
    /// Marketplace type identifier (e.g., "Trendyol", "Amazon", "Shopify")
    /// </summary>
    public required string MarketplaceType { get; set; }

    /// <summary>
    /// External order ID from the marketplace
    /// </summary>
    public required string ExternalOrderId { get; set; }

    /// <summary>
    /// Internal order number (system-generated)
    /// </summary>
    public required string OrderNumber { get; set; }

    /// <summary>
    /// Order date from the marketplace
    /// </summary>
    public required DateTime OrderDate { get; set; }

    /// <summary>
    /// Current order status
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Customer information
    /// </summary>
    public required CustomerInfo CustomerInfo { get; set; }

    /// <summary>
    /// Total order amount (excluding tax)
    /// </summary>
    public required Money TotalAmount { get; set; }

    /// <summary>
    /// Currency code (ISO 4217)
    /// </summary>
    public required string Currency { get; set; }

    /// <summary>
    /// Order items
    /// </summary>
    public required List<OrderItem> Items { get; set; } = new();

    /// <summary>
    /// Shipping provider identifier (if assigned)
    /// </summary>
    public string? ShippingProviderId { get; set; }

    /// <summary>
    /// Tracking number (if shipped)
    /// </summary>
    public string? TrackingNumber { get; set; }

    /// <summary>
    /// Notes or comments about the order
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Validates the order before creation
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when order validation fails</exception>
    public void Validate()
    {
        if (Items == null || Items.Count == 0)
            throw new InvalidOperationException("Order must have at least one item.");

        if (TotalAmount.Amount <= 0)
            throw new InvalidOperationException("Order total amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(MarketplaceType))
            throw new InvalidOperationException("Marketplace type is required.");

        if (string.IsNullOrWhiteSpace(ExternalOrderId))
            throw new InvalidOperationException("External order ID is required.");
    }

    /// <summary>
    /// Checks if order can be cancelled
    /// </summary>
    public bool CanBeCancelled()
    {
        return Status != OrderStatus.Shipped && 
               Status != OrderStatus.Delivered && 
               Status != OrderStatus.Cancelled;
    }

    /// <summary>
    /// Checks if status transition is valid
    /// </summary>
    public bool CanTransitionTo(OrderStatus newStatus)
    {
        // Cannot go back from Shipped to Confirmed
        if (Status == OrderStatus.Shipped && newStatus == OrderStatus.Confirmed)
            return false;

        // Cannot go back from Delivered
        if (Status == OrderStatus.Delivered && newStatus != OrderStatus.Returned)
            return false;

        // Cannot go back from Cancelled
        if (Status == OrderStatus.Cancelled)
            return false;

        return true;
    }

    /// <summary>
    /// Transitions order to a new status
    /// </summary>
    /// <param name="newStatus">New status to transition to</param>
    /// <exception cref="InvalidOperationException">Thrown when transition is not allowed</exception>
    public void TransitionTo(OrderStatus newStatus)
    {
        if (!CanTransitionTo(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition order from {Status} to {newStatus}.");

        Status = newStatus;
        MarkAsUpdated();
    }

    /// <summary>
    /// Calculates total order amount including tax
    /// </summary>
    public Money CalculateTotalWithTax()
    {
        var total = TotalAmount;

        foreach (var item in Items)
        {
            var itemTax = item.CalculateTaxAmount();
            total = total + itemTax;
        }

        return total;
    }
}

