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
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.PostNotifications;

public class PostCommentedConsumer(
    INotificationRepository notificationRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<PostCommented>
{
    public async Task Consume(ConsumeContext<PostCommented> context)
    {
        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.PostCommented);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(PostCommentedConsumer)}");
        }

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.AccountId, notification.NotificationId);
        var accountNotificationPermission = accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException($"Notification Permission not found for account {context.Message.AccountId} while working on {typeof(PostCommentedConsumer)}");
        }

        var account = await IdentityGrpcClient.GetAccountById(context.Message.AccountId, context.CancellationToken);

        var deeplinkUrl = DeeplinkRoutes.PostDetail(context.Message.PostId);
        var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}");
        var emailBody = EmailBodyReplacer(context, notification, account);

        var accountNotification = new AccountNotification(context.Message.AccountId, notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushText ?? "-", new SocialMessageObject
            {
                Id = context.Message.PostId,
                ProfilePicture = context.Message.CommentAccountImageUrl.ToAbsoluteUrl(),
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
    
    private static string? EmailBodyReplacer(ConsumeContext<PostCommented> context, Notification notification, GetAccountByIdResponse account)
    {
        return notification.EmailBody?
            .Replace("{first_name}", $"{account.FirstName}")
            .Replace("{from_user}", context.Message.FullName)
            .Replace("{id}", context.Message.PostId.ToString());
    }
}

public class PostCommentedConsumerDefinition : ConsumerDefinition<PostCommentedConsumer>
{
    public PostCommentedConsumerDefinition()
    {
        EndpointName = "post_commented";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PostCommentedConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}