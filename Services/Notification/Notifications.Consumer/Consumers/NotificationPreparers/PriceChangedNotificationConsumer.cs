using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Consumer.Extensions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.Accounts;
using Notifications.Data.Relational.Specifications.ClassifiedAdNotificationSettings;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.NotificationPreparers;

public class PriceChangedNotificationConsumer(
    IBus bus,
    INotificationRepository notificationRepository,
    IClassifiedAdNotificationSettingRepository classifiedAdNotificationSettingRepository,
    IFavoriteListClassifiedAdRepository favoriteListClassifiedAdRepository,
    IAccountRepository accountRepository,
    IAccountNotificationRepository accountNotificationRepository,
    IRequestClient<GetClassifiedAdSummaryEvent> client)
    : IConsumer<ClassifiedAdPriceUpdatedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdPriceUpdatedEvent> context)
    {
        if (context.Message.NewPrice == 0 || context.Message.NewPrice == context.Message.OldPrice) return;

        var notificationSpecification = new GetNotificationByTypeSpecification(NotificationType.ClassifiedAdPriceChanged);
        var notification = notificationRepository.Get(notificationSpecification);

        if (notification == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(PriceChangedNotificationConsumer)}");
        }

        var classifiedAdData = await client.GetResponse<ClassifiedAdSummary>(new GetClassifiedAdSummaryEvent(context.Message.ClassifiedAdId));

        if (classifiedAdData?.Message == null) return;

        var settingSpecification = new GetActiveClassifiedAdNotificationSettingByClassifiedAdSpecification(context.Message.ClassifiedAdId);
        var settings = classifiedAdNotificationSettingRepository.GetAll(settingSpecification);

        var settingsAccounts = settings.Where(w => !w.HasPriceLimit || (w.HasPriceLimit && w.PriceLimit < context.Message.NewPrice));
        var settingsAccountsForEmail = settingsAccounts.Where(w => w.EmailNotification);
        var settingsAccountsForPush = settingsAccounts.Where(w => w.PushNotification);

        var favorites = await ClassifiedAdGrpcClient.GetAccountsByFavoriteClassifiedAdId(context.Message.ClassifiedAdId);
        var favoriteAccountsForEmail = favorites.Accounts.Where(w => w.IsEmailEnabled).Select(s => Guid.Parse(s.AccountId));
        var favoriteAccountsForPush = favorites.Accounts.Where(w => w.IsPushEnabled).Select(s => Guid.Parse(s.AccountId));

        HashSet<Guid> accountIdsForEmail = [..settingsAccountsForEmail.Select(s => s.AccountId)];
        accountIdsForEmail.UnionWith(favoriteAccountsForEmail);

        HashSet<Guid> accountIdsForPush = [..settingsAccountsForPush.Select(s => s.AccountId)];
        accountIdsForPush.UnionWith(favoriteAccountsForPush);

        HashSet<Guid> accountIdsForDbInsert = [..accountIdsForEmail, ..accountIdsForPush];
        var accountsSpecification = new GetAccountsByIdsSpecification(accountIdsForDbInsert.ToList());
        var accounts = accountRepository.GetAll(accountsSpecification).ToList();


        await SaveToDatabase(context, accounts, notification, classifiedAdData);
        var deeplinkUrl = DeeplinkRoutes.ClassifiedAdDetail(classifiedAdData.Message.slug ?? "ilan", classifiedAdData.Message.ListingNumber);


        foreach (var account in accounts.Where(w => accountIdsForPush.Contains(w.AccountId)))
        {
            var pushText = notification.PushText?.Replace("{user}", $"{account.FirstName}");
            await bus.Publish(new PushNotificationEvent(account.Email, notification.Name ?? "", pushText, Data: classifiedAdData.Message, Url: deeplinkUrl));
        }

        foreach (var account in accounts.Where(w => accountIdsForEmail.Contains(w.AccountId)))
        {
            var emailBody = notification.EmailBody.ReplaceEmailProperties(
                account.FirstName,
                classifiedAdData.Message.Title,
                classifiedAdData.Message.Metadata,
                classifiedAdData.Message.ListingNumber,
                classifiedAdData.Message.ApprovedAt,
                context.Message.NewPrice,
                context.Message.currency,
                context.Message.OldPrice,
                classifiedAdData.Message.ImageUrl.ToAbsoluteUrl(),
                $"{ApiConfigurationConstants.WebUrl}{deeplinkUrl}"
            );

            await bus.Publish(new EmailNotificationEvent(account.Email, notification.Name ?? "", emailBody, Data: classifiedAdData.Message, Url: deeplinkUrl));
        }
    }

    private async Task SaveToDatabase(ConsumeContext<ClassifiedAdPriceUpdatedEvent> context, List<Account>? accounts, Notification notification, Response<ClassifiedAdSummary> classifiedAdData)
    {
        var accountNotifications = accounts?.Select(s =>
            new AccountNotification(s.AccountId, notification.NotificationModuleType,
                notification.NotificationType,
                NotificationTargetType.InApp, notification.Name ?? "-", notification.PushText.Replace("{user}", s.FirstName) ?? "-",
                new ClassifiedAdObject()
                {
                    ClassifiedAdId = classifiedAdData.Message.ClassifiedAdId,
                    ListingNumber = classifiedAdData.Message.ListingNumber,
                    Title = classifiedAdData.Message.Title,
                    Price = context.Message.NewPrice,
                    OldPrice = context.Message.OldPrice,
                    Currency = context.Message.currency,
                    ImageUrl = classifiedAdData.Message.ImageUrl,
                    Location = classifiedAdData.Message.Location,
                    ApprovedAt = classifiedAdData.Message.ApprovedAt,
                    Metadata = classifiedAdData.Message.Metadata
                })).ToList();

        accountNotificationRepository.AddRange(accountNotifications);
        await accountNotificationRepository.SaveAsync();
    }
}

public class PriceChangedNotificationConsumerDefinition : ConsumerDefinition<PriceChangedNotificationConsumer>
{
    public PriceChangedNotificationConsumerDefinition()
    {
        EndpointName = "notification_classified_ad_price_change";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PriceChangedNotificationConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}