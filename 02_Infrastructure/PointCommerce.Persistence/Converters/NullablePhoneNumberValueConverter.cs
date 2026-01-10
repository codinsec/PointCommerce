using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Persistence.Converters;

/// <summary>
/// EF Core value converter for nullable PhoneNumber value object.
/// Converts PhoneNumber? to/from string for database storage.
/// </summary>
public class NullablePhoneNumberValueConverter : ValueConverter<PhoneNumber?, string?>
{
    public NullablePhoneNumberValueConverter() : base(
        phone => phone == null ? null : phone.Value,
        value => string.IsNullOrWhiteSpace(value) ? null : new PhoneNumber(value))
    {
    }
}

