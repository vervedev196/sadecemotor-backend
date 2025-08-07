using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SadeceMotor.Shared.EntityFramework.Converters;

public class DateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public DateTimeConverter()
        : base(write => write.HasValue ? DateTime.SpecifyKind(write.Value, DateTimeKind.Utc) : null,
            read => read.HasValue ? read.Value.ToUniversalTime() : null)
    {
    }
}