using MassTransit;
using Notifications.Consumer.Consumers.EventNotifications;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Conversations;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.ConversationNotifications;

public class ConversationMessageReceivedConsumer(
    INotificationRepository notificationRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<ConversationMessageReceived>
{
    public async Task Consume(ConsumeContext<ConversationMessageReceived> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.ConversationMessageReceived);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(LeftFromEventConsumer)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.To, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException($"Notification Permission not found for account {context.Message.To} while working on {typeof(LeftFromEventConsumer)}");
        }

        var account = await IdentityGrpcClient.GetAccountById(context.Message.To, context.CancellationToken);

        
        var pushText = notification.PushText?.Replace("{toUser}", $"{account.FirstName}").Replace("{fromUser}", $"{context.Message.FromFullName}");
        var emailBody = EmailBodyReplacer(context, notification, account);

        var accountNotification = new AccountNotification(context.Message.To, notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushText ?? "-", new SocialMessageObject
            {
                Id = context.Message.From,
                ProfilePicture = context.Message.FromImageUrl,
            });

        accountNotificationRepository.Add(accountNotification);
        await accountNotificationRepository.SaveAsync();

        const string deeplinkUrl = DeeplinkRoutes.SocialMessages;
        var pushDeeplinkUrl = DeeplinkRoutes.SocialMessageAccountDetail(context.Message.From);
        
        if (accountNotificationPermission.Mobile && !string.IsNullOrWhiteSpace(pushText))
        {
            await context.Publish(new PushNotificationEvent(account.Email, notification.Name ?? "", pushText, Data: accountNotification.SocialMessageData, Url: pushDeeplinkUrl));
        }

        if (accountNotificationPermission.Email && !string.IsNullOrWhiteSpace(emailBody))
        {
            await context.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: null, Url: deeplinkUrl));
        }
    }
    
    private static string? EmailBodyReplacer(ConsumeContext<ConversationMessageReceived> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{from_user}", context.Message.FromFullName);
    }
}

public class ConversationMessageReceivedConsumerDefinition : ConsumerDefinition<ConversationMessageReceivedConsumer>
{
    public ConversationMessageReceivedConsumerDefinition()
    {
        EndpointName = "conversation_message_received";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ConversationMessageReceivedConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}