using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Core.Orders;

/// <summary>
/// Represents an item within an order.
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Unique identifier of the order item
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Order identifier this item belongs to
    /// </summary>
    public required Guid OrderId { get; init; }

    /// <summary>
    /// Product SKU
    /// </summary>
    public required string Sku { get; set; }

    /// <summary>
    /// Product name at the time of order
    /// </summary>
    public required string ProductName { get; set; }

    /// <summary>
    /// Quantity ordered
    /// </summary>
    public required int Quantity { get; set; }

    /// <summary>
    /// Unit price at the time of order
    /// </summary>
    public required Money UnitPrice { get; set; }

    /// <summary>
    /// Tax rate (e.g., 0.20 for 20%)
    /// </summary>
    public decimal TaxRate { get; set; }

    /// <summary>
    /// Discount amount applied to this item
    /// </summary>
    public Money? DiscountAmount { get; set; }

    /// <summary>
    /// Calculates the line total (quantity * unit price - discount)
    /// </summary>
    public Money CalculateLineTotal()
    {
        var subtotal = UnitPrice * Quantity;
        
        if (DiscountAmount != null)
        {
            return subtotal - DiscountAmount;
        }

        return subtotal;
    }

    /// <summary>
    /// Calculates the tax amount for this line item
    /// </summary>
    public Money CalculateTaxAmount()
    {
        var lineTotal = CalculateLineTotal();
        return new Money(lineTotal.Amount * TaxRate, lineTotal.Currency);
    }

    /// <summary>
    /// Calculates the total amount including tax
    /// </summary>
    public Money CalculateTotalWithTax()
    {
        var lineTotal = CalculateLineTotal();
        var taxAmount = CalculateTaxAmount();
        return lineTotal + taxAmount;
    }
}

