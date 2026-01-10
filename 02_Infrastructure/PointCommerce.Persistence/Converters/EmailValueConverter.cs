using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using PointCommerce.Core.Common.ValueObjects;

namespace PointCommerce.Persistence.Converters;

/// <summary>
/// EF Core value converter for Email value object.
/// Converts Email to/from string for database storage.
/// </summary>
public class EmailValueConverter : ValueConverter<Email, string>
{
    public EmailValueConverter() : base(
        email => email.Value,
        value => new Email(value))
    {
    }
}

