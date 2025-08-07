using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Friendships;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.FriendshipNotifications;

public class FriendshipRequestedConsumer(
    INotificationRepository notificationRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<FriendshipRequested>
{
    public async Task Consume(ConsumeContext<FriendshipRequested> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.FriendshipRequested);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(FriendshipRequested)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.ToAccountId, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException($"Notification Permission not found for account {context.Message.ToAccountId} while working on {typeof(FriendshipRequested)}");
        }
        
        var account = await IdentityGrpcClient.GetAccountById(context.Message.ToAccountId, context.CancellationToken);

        var deeplinkUrl = DeeplinkRoutes.SocialAccountProfile(context.Message.FromAccountId.ToString());
        var pushText = notification.PushText?.Replace("{fromUser}", $"{context.Message.FromFullName}").Replace("{toUser}", context.Message.ToFullName);
        var emailBody = EmailBodyReplacer(context, notification, account);

        var accountNotification = new AccountNotification(context.Message.ToAccountId, notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushText ?? "-", new SocialMessageObject
            {
                Id = context.Message.FromAccountId,
                ProfilePicture = context.Message.FromProfileImageUrl,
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
    
    private static string? EmailBodyReplacer(ConsumeContext<FriendshipRequested> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{full_name}", context.Message.FromFullName)
            .Replace("{id}", context.Message.FromAccountId.ToString());
    }
}

public class FriendshipRequestedConsumerDefinition : ConsumerDefinition<FriendshipRequestedConsumer>
{
    public FriendshipRequestedConsumerDefinition()
    {
        EndpointName = "friendship_requested";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<FriendshipRequestedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}