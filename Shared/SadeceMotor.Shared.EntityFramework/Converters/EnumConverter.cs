using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SadeceMotor.Shared.EntityFramework.Converters;

public class EnumConverter<TEnum> : ValueConverter<TEnum, string>
{
    public EnumConverter()
        :base(write => write.ToString(),
            read => (TEnum)Enum.Parse(typeof(TEnum), read))
    {
    }
}