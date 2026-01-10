using System.Text.RegularExpressions;

namespace PointCommerce.Core.Common.ValueObjects;

/// <summary>
/// Value object containing phone number.
/// Includes international format validation.
/// </summary>
public sealed record PhoneNumber
{
    // E.164 format: +[country code][number] (e.g., +905551234567)
    private static readonly Regex PhoneRegex = new(
        @"^\+[1-9]\d{1,14}$",
        RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(250));

    /// <summary>
    /// Phone number (in E.164 format)
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Creates a PhoneNumber value object.
    /// </summary>
    /// <param name="phoneNumber">Phone number (in E.164 format: +905551234567)</param>
    /// <exception cref="ArgumentException">Thrown when phone number format is invalid</exception>
    public PhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            throw new ArgumentException("PhoneNumber cannot be null or empty.", nameof(phoneNumber));

        var trimmedPhone = phoneNumber.Trim();

        // E.164 format validation
        if (!PhoneRegex.IsMatch(trimmedPhone))
            throw new ArgumentException(
                $"Invalid phone number format. Expected E.164 format (e.g., +905551234567), got: {phoneNumber}",
                nameof(phoneNumber));

        Value = trimmedPhone;
    }

    public static implicit operator string(PhoneNumber phoneNumber) => phoneNumber.Value;

    public override string ToString() => Value;
}

