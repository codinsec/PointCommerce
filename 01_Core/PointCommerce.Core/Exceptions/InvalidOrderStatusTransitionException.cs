using PointCommerce.Core.Orders;

namespace PointCommerce.Core.Exceptions;

/// <summary>
/// Exception thrown when an invalid order status transition is attempted.
/// </summary>
public class InvalidOrderStatusTransitionException : DomainException
{
    /// <summary>
    /// Current order status
    /// </summary>
    public OrderStatus CurrentStatus { get; }

    /// <summary>
    /// Attempted new status
    /// </summary>
    public OrderStatus AttemptedStatus { get; }

    public InvalidOrderStatusTransitionException(OrderStatus currentStatus, OrderStatus attemptedStatus) 
        : base(
            "INVALID_ORDER_STATUS_TRANSITION", 
            $"Cannot transition order from {currentStatus} to {attemptedStatus}.")
    {
        CurrentStatus = currentStatus;
        AttemptedStatus = attemptedStatus;
    }
}

