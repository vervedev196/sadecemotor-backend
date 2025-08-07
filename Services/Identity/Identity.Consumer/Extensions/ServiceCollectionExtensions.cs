using System.Reflection;
using Identity.Consumer.Consumers.AccountPackages;
using Identity.Consumer.Consumers.Accounts;
using Identity.Consumer.Consumers.BusinessAccounts;
using Identity.Consumer.Consumers.Logging;
using Identity.Consumer.Consumers.RequestLoginCodes;
using Identity.Data.ElasticSearch.Extensions;
using Identity.Data.Relational;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Messaging.JetSMS;
using SadeceMotor.Shared.Services.Insider;
using Serilog;
using CreateAccountConsumerDefinition = Identity.Consumer.Consumers.Accounts.CreateAccountConsumerDefinition;

namespace Identity.Consumer.Extensions;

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

        services.AddHttpClient();
        services.AddScoped<IEmailService, InsiderEmailService>();
        services.AddScoped<ISmsService, JetSmsSender>();
        services.AddScoped<IInsiderClient, InsiderClient>();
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
            configurator.AddConsumer<PaymentCompletedConsumer, PaymentCompletedConsumerDefinition>();
            configurator.AddConsumer<QuotaDecreaseConsumer, QuotaDecreaseConsumerDefinition>();

            configurator.AddConsumer<CreateAccountConsumer, CreateAccountConsumerDefinition>();
            configurator.AddConsumer<UpdateAccountConsumer, UpdateAccountConsumerDefinition>();
            configurator.AddConsumer<DeleteAccountConsumer, DeleteAccountConsumerDefinition>();

            configurator.AddConsumer<CreateBusinessAccountConsumer, CreateBusinessAccountConsumerDefinition>();
            configurator.AddConsumer<UpdateBusinessAccountConsumer, UpdateBusinessAccountConsumerDefinition>();
            configurator.AddConsumer<DeleteBusinessAccountConsumer, DeleteBusinessAccountConsumerDefinition>();
            
            configurator.AddConsumer<LoginCodeRequestedConsumer, LoginCodeRequestedConsumerDefinition>();
            
            configurator.AddConsumer<LoggingConsumer, LoggingConsumerDefinition>();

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