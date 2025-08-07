using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Newtonsoft.Json;
using SadeceMotor.Shared.Constants;

namespace SadeceMotor.Shared.EntityFramework.Converters;

public class JsonConverter<T> : ValueConverter<T, string>
{
    public JsonConverter()
        : base(write => JsonConvert.SerializeObject(write, JsonConstants.SerializerSettings),
            read => JsonConvert.DeserializeObject<T>(read, JsonConstants.SerializerSettings)
        )
    {
    }
}