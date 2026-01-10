using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Persistence.Converters;

/// <summary>
/// EF Core value converter for PhoneNumber value object.
/// Converts PhoneNumber to/from string for database storage.
/// </summary>
public class PhoneNumberValueConverter : ValueConverter<PhoneNumber, string>
{
    public PhoneNumberValueConverter() : base(
        phone => phone.Value,
        value => new PhoneNumber(value))
    {
    }
}

