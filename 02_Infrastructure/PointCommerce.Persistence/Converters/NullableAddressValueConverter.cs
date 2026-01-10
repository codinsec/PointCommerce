using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Persistence.Converters;

/// <summary>
/// EF Core value converter for nullable Address value object.
/// Converts Address? to/from JSON string for database storage.
/// </summary>
public class NullableAddressValueConverter : ValueConverter<Address?, string?>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public NullableAddressValueConverter() : base(
        address => address == null ? null : JsonSerializer.Serialize(address, JsonOptions),
        value => string.IsNullOrWhiteSpace(value) ? null : JsonSerializer.Deserialize<Address>(value, JsonOptions)!)
    {
    }
}

