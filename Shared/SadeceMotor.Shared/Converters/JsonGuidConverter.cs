using Newtonsoft.Json;

namespace SadeceMotor.Shared.Converters;

public class GuidConverter : JsonConverter<Guid?>
{
    public override void WriteJson(JsonWriter writer, Guid? value, JsonSerializer serializer)
    {
        writer.WriteValue(value.ToString());
    }

    public override Guid? ReadJson(JsonReader reader, Type objectType, Guid? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.String)
        {
            var stringValue = reader.Value?.ToString();
            if (Guid.TryParse(stringValue, out Guid result))
            {
                return result;
            }
        }
        
        return null;
    }
}

public class GuidListConverter : JsonConverter<List<Guid?>?>
{
    public override void WriteJson(JsonWriter writer, List<Guid?>? value, JsonSerializer serializer)
    {
        if (value == null)
        {
            writer.WriteNull();
            return;
        }

        writer.WriteStartArray();
        foreach (var item in value)
        {
            writer.WriteValue(item.ToString());
        }
        writer.WriteEndArray();
    }

    public override List<Guid?>? ReadJson(JsonReader reader, Type objectType, List<Guid?>? existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.StartArray)
        {
            var list = new List<Guid?>();
            while (reader.Read() && reader.TokenType != JsonToken.EndArray)
            {
                if (reader.TokenType != JsonToken.String) continue;
                
                var stringValue = reader.Value?.ToString();
                if (Guid.TryParse(stringValue, out Guid result))
                {
                    list.Add(result);
                }
            }

            return list;
        }

        return null;
    }
}