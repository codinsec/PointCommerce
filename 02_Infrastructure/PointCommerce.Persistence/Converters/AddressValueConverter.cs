using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Persistence.Converters;

/// <summary>
/// EF Core value converter for Address value object.
/// Converts Address to/from JSON string for database storage.
/// </summary>
public class AddressValueConverter : ValueConverter<Address, string>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AddressValueConverter() : base(
        address => JsonSerializer.Serialize(address, JsonOptions),
        value => JsonSerializer.Deserialize<Address>(value, JsonOptions)!)
    {
    }
}

