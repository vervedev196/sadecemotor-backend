using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Contracts.Social.Posts;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.PostNotifications;

public class PostSharedConsumer(
    INotificationRepository notificationRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<PostShared>
{
    public async Task Consume(ConsumeContext<PostShared> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.PostShared);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(PostSharedConsumer)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.AccountId, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException($"Notification Permission not found for account {context.Message.AccountId} while working on {typeof(PostSharedConsumer)}");
        }

        var account = await IdentityGrpcClient.GetAccountById(context.Message.AccountId, context.CancellationToken);

        var deeplinkUrl = DeeplinkRoutes.PostDetail(context.Message.PostId);
        var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}");
        var emailBody = EmailBodyReplacer(context, notification, account);

        var accountNotification = new AccountNotification(context.Message.AccountId, notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushText ?? "-", new SocialMessageObject
            {
                Id = context.Message.PostId,
                ProfilePicture = context.Message.SharedAccountImageUrl 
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
    
    private static string? EmailBodyReplacer(ConsumeContext<PostShared> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{id}", context.Message.PostId.ToString());
    }
}

public class PostSharedConsumerDefinition : ConsumerDefinition<PostSharedConsumer>
{
    public PostSharedConsumerDefinition()
    {
        EndpointName = "post_shared";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PostSharedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}