using System.Reflection;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using Serilog;
using Social.Consumer.Consumers.Accounts;
using Social.Consumer.Consumers.Communities;
using Social.Consumer.Consumers.Events;
using Social.Consumer.Consumers.Posts;
using Social.Data.ElasticSearch.Extensions;
using Social.Data.Relational;

namespace Social.Consumer.Extensions;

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

        services.AddSocialElasticSearch(configuration);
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
            configurator.AddConsumer<AccountUpdatedConsumer, AccountUpdatedConsumerDefinition>();
            
            configurator.AddConsumer<CreatePostConsumer, CreatePostConsumerDefinition>();
            configurator.AddConsumer<UpdatePostConsumer, UpdatePostConsumerDefinition>();
            configurator.AddConsumer<DeletePostConsumer, DeletePostConsumerDefinition>();
            
            configurator.AddConsumer<CreateCommunityConsumer, CreateCommunityConsumerDefinition>();
            configurator.AddConsumer<UpdateCommunityConsumer, UpdateCommunityConsumerDefinition>();
            configurator.AddConsumer<DeleteCommunityConsumer, DeleteCommunityConsumerDefinition>();
            
            configurator.AddConsumer<CreateEventConsumer, CreateEventConsumerDefinition>();
            configurator.AddConsumer<UpdateEventConsumer, UpdateEventConsumerDefinition>();
            configurator.AddConsumer<DeleteEventConsumer, DeleteEventConsumerDefinition>();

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