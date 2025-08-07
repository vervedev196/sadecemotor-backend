using Amazon.Runtime;
using Amazon.S3;
using ClassifiedAds.Data.Relational;
using MassTransit;
using Media.Consumer.Consumers;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Services;
using Serilog;

namespace Media.Consumer.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("db");
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(connectionString)
            .AddInterceptors(new SoftDeleteInterceptor()));

        services.Scan(scan => scan.FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(classes => classes.AssignableTo<IRepository>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );

        return services;
    }

    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfigurationManager configurationManager)
    {
        configurationManager.AddJsonFile("appsettings.json", false);
        
        var isDevelopment = Environment.GetEnvironmentVariable("RELEASE_TYPE");
        if (isDevelopment == "Development")
        {
            configurationManager.AddJsonFile("appsettings.Development.json", true);
        }
        else if (isDevelopment == "PreProduction")
        {
            configurationManager.AddJsonFile("appsettings.PreProduction.json", true);
        }
        
        var awsOptions = configurationManager.GetAWSOptions("AWS:Credentials");
        awsOptions.Credentials = new BasicAWSCredentials(configurationManager.GetSection("AWS:Credentials:AccessKey").Value, configurationManager.GetSection("AWS:Credentials:SecretKey").Value);
        services.AddDefaultAWSOptions(awsOptions);
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<IStorage, S3StorageService>();
        services.AddSerilog((context, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(configurationManager));
        return services;
    }
    
    public static IServiceCollection AddEventBus(this IServiceCollection services, IConfiguration configuration)
    {
        var host = configuration.GetSection("RabbitMQ:Host").Value;
        var virtualHost = configuration.GetSection("RabbitMQ:VirtualHost").Value ?? string.Empty;
        var username = configuration.GetSection("RabbitMQ:UserName").Value;
        var password = configuration.GetSection("RabbitMQ:Password").Value;

        services.AddMassTransit(configurator =>
        {
            configurator.AddConsumer<VideoConverterConsumer, VideoConverterConsumerDefinition>();

            configurator.UsingRabbitMq((context, cfg) =>
            {
                var url = new Uri($"{host}/{virtualHost}");
                cfg.Host(url, hostConfigurator =>
                {
                    hostConfigurator.Username(username);
                    hostConfigurator.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });
        return services;
    }
}