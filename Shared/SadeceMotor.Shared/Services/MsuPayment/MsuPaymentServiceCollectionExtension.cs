using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SadeceMotor.Shared.Services.MsuPayment;

public static class MsuPaymentServiceCollectionExtension
{
    public static IServiceCollection AddMsuPaymentIntegration(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MsuPaymentServiceConfig>(configuration.GetSection(nameof(MsuPaymentServiceConfig)));
        services.AddScoped<IMsuPaymentService, MsuPaymentService>();

        return services;
    }
}