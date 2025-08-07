using System.Reflection;
using Notifications.Data.Relational;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Notifications.Consumer.Consumers.AccountNotifications;
using Notifications.Consumer.Consumers.CommunicationPermissions;
using Notifications.Consumer.Consumers.CommunityNotifications;
using Notifications.Consumer.Consumers.CommunityNotificationSettings;
using Notifications.Consumer.Consumers.ConversationNotifications;
using Notifications.Consumer.Consumers.CourseNotifications;
using Notifications.Consumer.Consumers.EmailSenders;
using Notifications.Consumer.Consumers.EventNotifications;
using Notifications.Consumer.Consumers.FriendshipNotifications;
using Notifications.Consumer.Consumers.NotificationPreparers;
using Notifications.Consumer.Consumers.NotificationSenders;
using Notifications.Consumer.Consumers.PostNotifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.EntityFramework.Interceptors;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Messaging.JetIYS;
using SadeceMotor.Shared.Services.Insider;
using Serilog;

namespace Notifications.Consumer.Extensions;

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
        services.AddScoped<IPushService, InsiderPushService>();
        services.AddScoped<IInsiderClient, InsiderClient>();
        services.AddScoped<IJetIYSCommunicationPermission, JetIYSCommunicationPermission>();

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
            configurator.AddConsumer<CreateAccountNotificationPermissionsConsumer, CreateAccountNotificationPermissionsConsumerDefinition>();
            
            configurator.AddConsumer<ClassifiedAdApprovedNotificationConsumer, ClassifiedAdApprovedNotificationConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdExpireNotificationConsumer, ClassifiedAdExpireNotificationConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdFavoriteCountNotificationConsumer, ClassifiedAdFavoriteCountNotificationConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdRejectedNotificationConsumer, ClassifiedAdRejectedNotificationConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdRemovedNotificationConsumer, ClassifiedAdRemovedNotificationConsumerDefinition>();
            configurator.AddConsumer<ClassifiedAdViewCountNotificationConsumer, ClassifiedAdViewCountNotificationConsumerDefinition>();
            configurator.AddConsumer<PriceChangedNotificationConsumer, PriceChangedNotificationConsumerDefinition>();
            
            configurator.AddConsumer<ConversationMessageNotificationConsumer, ConversationMessageNotificationConsumerDefinition>();
            
            configurator.AddConsumer<FriendshipRequestedConsumer, FriendshipRequestedConsumerDefinition>();
            
            configurator.AddConsumer<EmailNotificationConsumer, EmailNotificationConsumerDefinition>();
            configurator.AddConsumer<EmailSendConsumer, EmailSendConsumerDefinition>();
            configurator.AddConsumer<PushNotificationConsumer, PushNotificationConsumerDefinition>();
            
            configurator.AddConsumer<CreateCommunityNotificationSettingsConsumer, CreateCommunityNotificationSettingsConsumerDefinition>();
            configurator.AddConsumer<DeleteCommunityNotificationSettingsConsumer, DeleteCommunityNotificationSettingsConsumerDefinition>();
            configurator.AddConsumer<CommunityJoinRequestApprovedConsumer, CommunityJoinRequestApprovedConsumerDefinition>();
            configurator.AddConsumer<CommunityJoinRequestRejectedConsumer, CommunityJoinRequestRejectedConsumerDefinition>();
            configurator.AddConsumer<LeftFromCommunityConsumer, LeftFromCommunityConsumerDefinition>();
            configurator.AddConsumer<CommunityJoinedConsumer, CommunityJoinedConsumerDefinition>();
            
            configurator.AddConsumer<PostLikedConsumer, PostLikedConsumerDefinition>();
            configurator.AddConsumer<PostSharedConsumer, PostSharedConsumerDefinition>();
            configurator.AddConsumer<PostCommentedConsumer, PostCommentedConsumerDefinition>();
            
            configurator.AddConsumer<JoinedEventConsumer, JoinedEventConsumerDefinition>();
            configurator.AddConsumer<LeftFromEventConsumer, LeftFromEventConsumerDefinition>();
            
            configurator.AddConsumer<ConversationMessageReceivedConsumer, ConversationMessageReceivedConsumerDefinition>();
            
            configurator.AddConsumer<OnlineCourseNotificationConsumer, OnlineCourseNotificationConsumerDefinition>();
            
            configurator.AddConsumer<ConsentRegisterConsumer, ConsentRegisterConsumerDefinition>();
            configurator.AddConsumer<ConsentUnregisterConsumer, ConsentUnregisterConsumerDefinition>();
            
            configurator.AddConsumer<CheckExistingIysConsentsConsumer, CheckExistingIysConsentsConsumerDefinition>();
            configurator.AddConsumer<SendWaitingIysConsentsConsumer, SendWaitingIysConsentsConsumerDefinition>();
            
            configurator.AddConsumer<ConsentDeleteConsumer, ConsentDeleteConsumerDefinition>();
            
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