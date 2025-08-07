using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Constants;

namespace ClassifiedAds.API.Grpc.Extensions;

public static class MvcBuilderExtensions
{
    public static IMvcBuilder AddJson(this IMvcBuilder services)
    {
        services.AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ContractResolver = JsonConstants.SerializerSettings.ContractResolver;
            options.SerializerSettings.Formatting = JsonConstants.SerializerSettings.Formatting;
            options.SerializerSettings.NullValueHandling = JsonConstants.SerializerSettings.NullValueHandling;
            options.SerializerSettings.ConstructorHandling = JsonConstants.SerializerSettings.ConstructorHandling;
            options.SerializerSettings.ReferenceLoopHandling = JsonConstants.SerializerSettings.ReferenceLoopHandling;
            options.SerializerSettings.Converters.Add(new StringEnumConverter());
        });
        return services;
    }
}