using System.Globalization;
using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Events;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.EventNotifications;

public class JoinedEventConsumer(
    INotificationRepository notificationRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<JoinedEvent>
{
    public async Task Consume(ConsumeContext<JoinedEvent> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.JoinedEvent);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(JoinedEventConsumer)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.AccountId, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException($"Notification Permission not found for account {context.Message.AccountId} while working on {typeof(JoinedEventConsumer)}");
        }

        var account = await IdentityGrpcClient.GetAccountById(context.Message.AccountId, context.CancellationToken);

        var deeplinkUrl = DeeplinkRoutes.EventDetail(context.Message.EventId);
        var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}").Replace("{eventName}", context.Message.EventName);
        var emailBody = EmailBodyReplacer(context, notification, account);

        var accountNotification = new AccountNotification(context.Message.AccountId, notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushText ?? "-", new SocialMessageObject
            {
                Id = context.Message.EventId,
                ProfilePicture = null
            });

        accountNotificationRepository.Add(accountNotification);
        await accountNotificationRepository.SaveAsync();

        if (accountNotificationPermission.Mobile && !string.IsNullOrWhiteSpace(pushText))
        {
            await context.Publish(new PushNotificationEvent(account.Email, notification.Name ?? "", pushText, Data: accountNotification.SocialMessageData, Url: deeplinkUrl));
        }

        if (accountNotificationPermission.Email && !string.IsNullOrWhiteSpace(emailBody))
        {
            await context.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: null, Url: deeplinkUrl));
        }
    }
    
    private static string? EmailBodyReplacer(ConsumeContext<JoinedEvent> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{event_cover_url}", context.Message.EventCoverUrl)
            .Replace("{event_name}", context.Message.EventName)
            .Replace("{event_date}", context.Message.EventDate?.AddHours(3).ToString("dd MMMM dddd HH:mm", new CultureInfo("tr-TR")))
            .Replace("{event_location}", context.Message.EventLocation)
            .Replace("{event_id}", context.Message.EventId.ToString());
    }
}

public class JoinedEventConsumerDefinition : ConsumerDefinition<JoinedEventConsumer>
{
    public JoinedEventConsumerDefinition()
    {
        EndpointName = "joined_event";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<JoinedEventConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}