using System.Reflection;
using System.Text;
using Newtonsoft.Json;

namespace SadeceMotor.Shared.Extensions;

public static class SerializationHelpers
{
    private static readonly JsonSerializerSettings JsonSerializerSettings =
        new() {NullValueHandling = NullValueHandling.Ignore};

    public static StringContent CreateJsonStringContent<T>(T data) where T : class
    {
        var serialized = Serialize(data);
        return new StringContent(serialized, Encoding.UTF8, "application/json");
    }

    internal static FormUrlEncodedContent CreateFormUrlEncodedContent<T>(T data) where T : class
    {
        var payloadKeyValuePairs = typeof(T)
            .GetProperties()
            .Select(x => new KeyValuePair<string, string>(x.JsonPropertyName(), x.GetValue(data)?.ToString()))
            .Where(p => !string.IsNullOrEmpty(p.Key) && !string.IsNullOrEmpty(p.Value))
            .ToList();

        return new FormUrlEncodedContent(payloadKeyValuePairs);
    }

    private static string Serialize<T>(T obj) where T : class
    {
        return JsonConvert.SerializeObject(obj, JsonSerializerSettings);
    }

    private static string JsonPropertyName(this PropertyInfo property)
    {
        return property.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName ?? string.Empty;
    }
}