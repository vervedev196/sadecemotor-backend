using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace SadeceMotor.Shared.Constants;

public class JsonConstants
{
    public static readonly JsonSerializerSettings SerializerSettings = new()
    {
        ContractResolver = new CustomContractResolver(),
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
    };
}

public class CustomContractResolver : DefaultContractResolver
{
    public CustomContractResolver()
    {
        NamingStrategy = new CamelCaseNamingStrategy();
    }
    protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
    {
        var jsonProperty = base.CreateProperty(member, memberSerialization);
        if (!jsonProperty.Writable)
        {
            var property = member as PropertyInfo;
            if (property != null)
            {
                var hasNonPublicSetter = property.GetSetMethod(true) != null;
                jsonProperty.Writable = hasNonPublicSetter;
            }
        }
        return jsonProperty;
    }
}