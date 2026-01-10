namespace PointCommerce.Core.Exceptions;

/// <summary>
/// Exception thrown when an order is not found.
/// </summary>
public class OrderNotFoundException : DomainException
{
    public OrderNotFoundException(Guid orderId) 
        : base("ORDER_NOT_FOUND", $"Order with ID {orderId} was not found.")
    {
    }

    public OrderNotFoundException(string orderNumber) 
        : base("ORDER_NOT_FOUND", $"Order with number {orderNumber} was not found.")
    {
    }
}

