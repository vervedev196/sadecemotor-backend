using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Accounts;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.ClassifiedAd.Conversations;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace Notifications.Consumer.Consumers.NotificationPreparers;

public class ConversationMessageNotificationConsumer(
    IBus bus,
    INotificationRepository notificationRepository,
    IAccountRepository accountRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository,
    IRequestClient<GetClassifiedAdSummaryEvent> client)
    : IConsumer<ConversationMessageEvent>
{
    public async Task Consume(ConsumeContext<ConversationMessageEvent> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.ClassifiedAdNewMessage);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(ClassifiedAdApprovedNotificationConsumer)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.AccountId, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException(
                $"Notification Permission not found for account {context.Message.AccountId} while working on {typeof(ClassifiedAdApprovedNotificationConsumer)}");
        }

        /*var classifiedAdData =
            await client.GetResponse<ClassifiedAdSummary>(
                new GetClassifiedAdSummaryEvent(context.Message.ClassifiedAdId));

        if (classifiedAdData?.Message == null) return;
        */
        var senderAccountSpecification = new GetAccountsByIdsSpecification(context.Message.SenderId);
        var senderAccount = accountRepository.Get(senderAccountSpecification);

        var data = new ConversationMessageObject()
        {
            ConversationId = context.Message.ConversationId,
            Message = context.Message.Message,
            SenderName = $"{senderAccount?.FirstName ?? string.Empty} {senderAccount?.LastName ?? string.Empty}",
        };

        var deeplinkUrl = DeeplinkRoutes.ProfileMessageDetail(context.Message.ConversationId.ToString());
        var accountSpecification = new GetAccountsByIdsSpecification(context.Message.AccountId);
        var account = accountRepository.Get(accountSpecification);

        var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}");
        var pushHtmlText = notification.PushText?.Replace("{user}", $"<strong>{account.FirstName}</strong>");
        var emailBody = notification.EmailBody?.Replace("{first_name}", $"{account.FirstName}")
            .Replace("{from_user}", $"{senderAccount?.FirstName} {senderAccount?.LastName}");

        var accountNotification = new AccountNotification(account.AccountId, notification.NotificationModuleType, notification.NotificationType, NotificationTargetType.InApp,
            notification.Name ?? "-", pushHtmlText ?? "-", data);
        accountNotificationRepository.Add(accountNotification);
        await accountNotificationRepository.SaveAsync();

        if (accountNotificationPermission.Mobile && !string.IsNullOrWhiteSpace(pushText))
        {
            await bus.Publish(new PushNotificationEvent(account.Email, notification.Name ?? "", pushText, Data: data, Url: deeplinkUrl));
        }

        if (accountNotificationPermission.Email && !string.IsNullOrWhiteSpace(emailBody))
        {
            await bus.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: data, Url: deeplinkUrl));
        }
    }
}

public class
    ConversationMessageNotificationConsumerDefinition : ConsumerDefinition<
    ConversationMessageNotificationConsumer>
{
    public ConversationMessageNotificationConsumerDefinition()
    {
        EndpointName = "notification_conversation_mmessage";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ConversationMessageNotificationConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}