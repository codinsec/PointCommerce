namespace PointCommerce.Core.Common.ValueObjects;

/// <summary>
/// Value object containing currency and amount information.
/// Immutable and includes validation.
/// </summary>
public sealed record Money
{
    /// <summary>
    /// Amount of money. Cannot be negative.
    /// </summary>
    public decimal Amount { get; init; }

    /// <summary>
    /// Currency code (ISO 4217 standard: TRY, USD, EUR, etc.)
    /// </summary>
    public string Currency { get; init; }

    /// <summary>
    /// Creates a Money value object.
    /// </summary>
    /// <param name="amount">Amount of money (cannot be negative)</param>
    /// <param name="currency">Currency code (ISO 4217)</param>
    /// <exception cref="ArgumentException">Thrown when amount is negative or currency is invalid</exception>
    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative.", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty.", nameof(currency));

        if (currency.Length != 3)
            throw new ArgumentException("Currency must be a 3-letter ISO 4217 code.", nameof(currency));

        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    /// <summary>
    /// Adds two Money values (must have the same currency).
    /// </summary>
    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new InvalidOperationException($"Cannot add {left.Currency} and {right.Currency}.");

        return new Money(left.Amount + right.Amount, left.Currency);
    }

    /// <summary>
    /// Subtracts two Money values (must have the same currency).
    /// </summary>
    public static Money operator -(Money left, Money right)
    {
        if (left.Currency != right.Currency)
            throw new InvalidOperationException($"Cannot subtract {left.Currency} and {right.Currency}.");

        return new Money(left.Amount - right.Amount, left.Currency);
    }

    /// <summary>
    /// Multiplies a Money value by a number.
    /// </summary>
    public static Money operator *(Money money, decimal multiplier)
    {
        return new Money(money.Amount * multiplier, money.Currency);
    }

    public override string ToString() => $"{Amount:N2} {Currency}";
}

