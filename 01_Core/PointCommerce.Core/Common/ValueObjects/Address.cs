namespace PointCommerce.Core.Common.ValueObjects;

/// <summary>
/// Value object containing address information.
/// Immutable and includes validation.
/// </summary>
public sealed record Address
{
    /// <summary>
    /// Street address (street, avenue, building number, etc.)
    /// </summary>
    public string Street { get; init; }

    /// <summary>
    /// City name
    /// </summary>
    public string City { get; init; }

    /// <summary>
    /// District/Region name
    /// </summary>
    public string? District { get; init; }

    /// <summary>
    /// Postal code
    /// </summary>
    public string? PostalCode { get; init; }

    /// <summary>
    /// Country code (ISO 3166-1 alpha-2: TR, US, DE, etc.)
    /// </summary>
    public string CountryCode { get; init; }

    /// <summary>
    /// Creates an Address value object.
    /// </summary>
    /// <param name="street">Street address</param>
    /// <param name="city">City name</param>
    /// <param name="countryCode">Country code (ISO 3166-1 alpha-2)</param>
    /// <param name="district">District/Region (optional)</param>
    /// <param name="postalCode">Postal code (optional)</param>
    /// <exception cref="ArgumentException">Thrown when required fields are empty or invalid</exception>
    public Address(string street, string city, string countryCode, string? district = null, string? postalCode = null)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("Street cannot be null or empty.", nameof(street));

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City cannot be null or empty.", nameof(city));

        if (string.IsNullOrWhiteSpace(countryCode))
            throw new ArgumentException("CountryCode cannot be null or empty.", nameof(countryCode));

        if (countryCode.Length != 2)
            throw new ArgumentException("CountryCode must be a 2-letter ISO 3166-1 alpha-2 code.", nameof(countryCode));

        Street = street;
        City = city;
        CountryCode = countryCode.ToUpperInvariant();
        District = district;
        PostalCode = postalCode;
    }

    public override string ToString()
    {
        var parts = new List<string> { Street };
        
        if (!string.IsNullOrWhiteSpace(District))
            parts.Add(District);
        
        parts.Add(City);
        
        if (!string.IsNullOrWhiteSpace(PostalCode))
            parts.Add(PostalCode);
        
        parts.Add(CountryCode);
        
        return string.Join(", ", parts);
    }
}

