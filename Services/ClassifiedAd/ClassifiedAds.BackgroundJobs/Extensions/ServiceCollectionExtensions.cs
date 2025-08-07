using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using ClassifiedAds.Data.ElasticSearch.Extensions;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.ElasticSearch.Repositories;
using ClassifiedAds.Data.Relational;
using Hangfire;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Services;
using SadeceMotor.Shared.Services.Insider;

namespace ClassifiedAds.BackgroundJobs.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultServices(this IServiceCollection services, IConfigurationManager configurationManager)
    {
        var awsOptions = configurationManager.GetAWSOptions("AWS:Credentials");
        awsOptions.Credentials = new BasicAWSCredentials(configurationManager.GetSection("AWS:Credentials:AccessKey").Value, configurationManager.GetSection("AWS:Credentials:SecretKey").Value);
        awsOptions.Region = RegionEndpoint.EUCentral1;
        services.AddDefaultAWSOptions(awsOptions);
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<IStorage, S3StorageService>();
        
        configurationManager.AddJsonFile("appsettings.json", false);
        
        var isDevelopment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        if (isDevelopment == "Development")
        {
            configurationManager.AddJsonFile("appsettings.Development.json", true);
        }
        else if (isDevelopment == "PreProduction")
        {
            configurationManager.AddJsonFile("appsettings.PreProduction.json", true);
        }

        services.AddFeatureManagement();
        services.AddHttpClient();
        services.AddSingleton<IEmailService, InsiderEmailService>();
        services.AddSingleton<IInsiderClient, InsiderClient>();
        services.AddScoped<IElasticClassifiedAdRepository, ElasticClassifiedAdRepository>();
        
        return services;
    }
    
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("db");
        services.AddDbContext<ApplicationDbContext>(options => options
            .UseNpgsql(connectionString));
            //.AddInterceptors(new SoftDeleteInterceptor()));

        services.Scan(scan => scan.FromAssemblyOf<ApplicationDbContext>()
            .AddClasses(classes => classes.AssignableTo<IRepository>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()
        );
        
        services.AddElasticSearch(configuration);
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
    
    public static IServiceCollection SetConstants(this IServiceCollection services, IConfiguration configuration)
    {
        var baseBucketUrl = configuration.GetSection("AWS:S3:BucketUrl").Value;
        StorageConstants.StorageBaseUrl = baseBucketUrl ?? "";

        return services;
    }
}