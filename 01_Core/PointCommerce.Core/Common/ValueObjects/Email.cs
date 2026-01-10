using System.Text.RegularExpressions;

namespace PointCommerce.Core.Common.ValueObjects;

/// <summary>
/// Value object containing email address.
/// Includes format validation.
/// </summary>
public sealed record Email
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase,
        TimeSpan.FromMilliseconds(250));

    /// <summary>
    /// Email address (normalized to lowercase)
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Creates an Email value object.
    /// </summary>
    /// <param name="email">Email address</param>
    /// <exception cref="ArgumentException">Thrown when email format is invalid</exception>
    public Email(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be null or empty.", nameof(email));

        var trimmedEmail = email.Trim();

        if (!EmailRegex.IsMatch(trimmedEmail))
            throw new ArgumentException($"Invalid email format: {email}", nameof(email));

        Value = trimmedEmail.ToLowerInvariant();
    }

    public static implicit operator string(Email email) => email.Value;

    public override string ToString() => Value;
}

