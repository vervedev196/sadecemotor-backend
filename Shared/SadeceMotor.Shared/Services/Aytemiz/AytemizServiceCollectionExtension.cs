using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SadeceMotor.Shared.Services.Aytemiz;

public static class AytemizServiceCollectionExtension
{
    public static IServiceCollection AddAytemizIntegration(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AytemizServiceConfig>(configuration.GetSection("Aytemiz:"+nameof(AytemizServiceConfig)));
        services.Configure<AytemizAuthConfig>(configuration.GetSection("Aytemiz:"+nameof(AytemizAuthConfig)));
        services.AddScoped<IAytemizCrmService, AytemizCrmService>();

        return services;
    }
}