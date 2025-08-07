using System.Reflection;
using ClassifiedAds.Consumer.Consumers.Accounts;
using ClassifiedAds.Consumer.Consumers.ClassifiedAds;
using ClassifiedAds.Data.ElasticSearch.Extensions;
using ClassifiedAds.Data.Relational;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using Serilog;

namespace ClassifiedAds.Consumer.Extensions;

public static class ServiceCollectionExtensions
{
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

        services.AddFeatureManagement();
        services.AddMediatR(options => { options.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()); });

        services.AddSerilog((context, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(configurationManager));
        return services;
    }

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
            configurator.AddConsumer<CreateClassifiedAdConsumer, CreateClassifiedAdConsumerDefinition>();
            configurator.AddConsumer<UpdateClassifiedAdConsumer, UpdateClassifiedAdConsumerDefinition>();
            configurator.AddConsumer<ApproveClassifiedAdConsumer, ApproveClassifiedAdConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdPaymentCompletedConsumer, ClassifiedAdPaymentCompletedConsumerDefinition>();
            configurator.AddConsumer<GetClassifiedAdSummaryConsumer, GetClassifiedAdSummaryConsumerDefinition>();
            configurator.AddConsumer<IncreaseImpressionCountConsumer, IncreaseImpressionCountConsumerDefinition>();
            configurator.AddConsumer<IncreaseClassifiedListViewConsumer, IncreaseClassifiedListViewConsumerDefinition>();
            configurator.AddConsumer<ClearClassifiedAdDataConsumer, AccountDeletedConsumerDefinition>();
            configurator.AddConsumer<RemoveClassifiedAdConsumer, RemoveClassifiedAdConsumerDefinition>();
            configurator.AddConsumer<ShowcaseCounterConsumer, ShowcaseCounterConsumerDefinition>();
            configurator.AddConsumer<FeedClassifiedAdEsDataConsumer, FeedClassifiedAdEsDataConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdSeenFromDiscoveryConsumer, ClassifiedAdSeenFromDiscoveryConsumerDefinition>();
            configurator.AddConsumer<UpdateClassifiedAdReferenceEntitiesConsumer, UpdateClassifiedAdReferenceEntitiesConsumerDefinition>();
            configurator.AddConsumer<CompleteClassifiedAdConsumer, CompleteClassifiedAdConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdsSearchedConsumer, ClassifiedAdsSearchedConsumerDefinition>();


            configurator.AddRequestClient<GetClassifiedAdSummaryEvent>(new Uri("exchange:request_classified_ad_summary"));
            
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