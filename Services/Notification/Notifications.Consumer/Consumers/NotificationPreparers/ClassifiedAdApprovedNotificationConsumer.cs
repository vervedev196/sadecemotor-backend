using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Consumer.Extensions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Accounts;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;

namespace Notifications.Consumer.Consumers.NotificationPreparers;

public class ClassifiedAdApprovedNotificationConsumer(
    IBus bus,
    INotificationRepository notificationRepository,
    IAccountRepository accountRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IRequestClient<GetClassifiedAdSummaryEvent> client)
    : IConsumer<ClassifiedAdApprovedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdApprovedEvent> context)
    {
        var notificationSpecification =
            new GetNotificationByTypeSpecification(NotificationType.ClassifiedAdApproved);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException(
                $"Notification not found while working on {typeof(ClassifiedAdApprovedNotificationConsumer)}");
        }


        var accountNotificationPermissionSpecification =
            new GetAccountNotificationPermissionByAccountIdSpecification(context.Message.AccountId,
                notification.NotificationId);
        var accountNotificationPermission =
            accountNotificationPermissionRepository.Get(accountNotificationPermissionSpecification);

        if (accountNotificationPermission == null)
        {
            throw new DatabaseException(
                $"Notification Permission not found for account {context.Message.AccountId} while working on {typeof(ClassifiedAdApprovedNotificationConsumer)}");
        }

        var classifiedAdData =
            await client.GetResponse<ClassifiedAdSummary>(
                new GetClassifiedAdSummaryEvent(context.Message.ClassifiedAdId));

        if (classifiedAdData?.Message == null) return;

        var accountSpecification = new GetAccountsByIdsSpecification(context.Message.AccountId);
        var account = accountRepository.Get(accountSpecification);
        var deeplinkUrl = DeeplinkRoutes.ClassifiedAdDetail(classifiedAdData.Message.slug ?? "ilan", classifiedAdData.Message.ListingNumber);
        var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}");
        var pushHtmlText = notification.PushText?.Replace("{user}", $"<strong>{account.FirstName}</strong>");

        var emailBody = notification.EmailBody?.ReplaceEmailProperties(
            account.FirstName,
            classifiedAdData.Message.Title,
            classifiedAdData.Message.Metadata,
            classifiedAdData.Message.ListingNumber,
            classifiedAdData.Message.ApprovedAt,
            classifiedAdData.Message.Price,
            classifiedAdData.Message.Currency,
            classifiedAdData.Message.OldPrice ?? classifiedAdData.Message.Price,
            classifiedAdData.Message.ImageUrl.ToAbsoluteUrl(),
            $"{ApiConfigurationConstants.WebUrl}{deeplinkUrl}"
        );

        var accountNotification = new AccountNotification(account.AccountId,
            notification.NotificationModuleType, notification.NotificationType,
            NotificationTargetType.InApp, notification.Name ?? "-", pushHtmlText ?? "-",
            new ClassifiedAdObject()
            {
                ClassifiedAdId = classifiedAdData.Message.ClassifiedAdId,
                ListingNumber = classifiedAdData.Message.ListingNumber,
                Title = classifiedAdData.Message.Title,
                Price = classifiedAdData.Message.Price,
                OldPrice = classifiedAdData.Message.Price != classifiedAdData.Message.OldPrice
                    ? classifiedAdData.Message.OldPrice
                    : null,
                Currency = classifiedAdData.Message.Currency,
                ImageUrl = classifiedAdData.Message.ImageUrl,
                Location = classifiedAdData.Message.Location,
                ApprovedAt = classifiedAdData.Message.ApprovedAt,
                Metadata = classifiedAdData.Message.Metadata
            });
        accountNotificationRepository.Add(accountNotification);
        await accountNotificationRepository.SaveAsync();

        var payload = new ClassifiedAdSummary
        (
            classifiedAdData.Message.ClassifiedAdId,
            classifiedAdData.Message.AccountId,
            classifiedAdData.Message.ListingNumber,
            classifiedAdData.Message.Title,
            classifiedAdData.Message.Price,
            classifiedAdData.Message.Price != classifiedAdData.Message.OldPrice ? classifiedAdData.Message.OldPrice : null,
            classifiedAdData.Message.Currency,
            classifiedAdData.Message.ImageUrl.ToAbsoluteUrl(),
            classifiedAdData.Message.Location,
            classifiedAdData.Message.ApprovedAt,
            classifiedAdData.Message.Metadata,
            classifiedAdData.Message.slug
        );
        if (accountNotificationPermission.Mobile && !string.IsNullOrWhiteSpace(pushText))
        {
            await bus.Publish(new PushNotificationEvent(account.Email, notification.Name ?? "", pushText, Data: payload, Url: deeplinkUrl));
        }

        if (accountNotificationPermission.Email && !string.IsNullOrWhiteSpace(emailBody))
        {
            await bus.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: payload, Url: deeplinkUrl));
        }
    }
}

public class
    ClassifiedAdApprovedNotificationConsumerDefinition : ConsumerDefinition<
    ClassifiedAdApprovedNotificationConsumer>
{
    public ClassifiedAdApprovedNotificationConsumerDefinition()
    {
        EndpointName = "notification_classified_ad_approved";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ClassifiedAdApprovedNotificationConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}