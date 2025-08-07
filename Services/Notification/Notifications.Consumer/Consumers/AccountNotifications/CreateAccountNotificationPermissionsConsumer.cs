using MassTransit;
using Notifications.Consumer.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.AccountNotificationsPermissions;
using Notifications.Data.Relational.Specifications.Accounts;
using Notifications.Data.Relational.Specifications.Notifications;
using SadeceMotor.Shared.Contracts.Identity.Accounts;
using SadeceMotor.Shared.Services;

namespace Notifications.Consumer.Consumers.AccountNotifications;

public class CreateAccountNotificationPermissionsConsumer(
    INotificationRepository notificationRepository,
    IAccountRepository accountRepository,
    IAccountNotificationPermissionRepository accountNotificationPermissionRepository)
    : IConsumer<AccountCreatedEvent>, IConsumer<AccountUpdatedEvent>
{
    public async Task Consume(ConsumeContext<AccountCreatedEvent> context)
    {
        await ExecuteAccountProcess(context.Message.AccountId, context.Message.FirstName, context.Message.LastName, context.Message.Email, context.Message.PhoneNumber);
    }

    public async Task Consume(ConsumeContext<AccountUpdatedEvent> context)
    {
        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds([context.Message.AccountId]);
        if (accounts == null || accounts.Accounts.Count == 0)
        {
            throw new GrpcDataException($"Kullanıcı hesabı bulunamadı.. : {context.Message.AccountId}");
        }

        var account = accounts.Accounts.First();

        await ExecuteAccountProcess(context.Message.AccountId, account.FirstName, account.LastName, account.Email, account.PhoneNumber);
    }

    private async Task ExecuteAccountProcess(Guid accountId, string firstName, string lastName, string email, string phoneNumber)
    {
        var notificationSpecification = new GetNotificationsSpecification();
        var notifications = notificationRepository.GetAll(notificationSpecification);

        if (notifications == null)
        {
            throw new DatabaseException($"Notification not found while working on {typeof(CreateAccountNotificationPermissionsConsumer)}");
        }

        var accountSpecification = new GetAccountsByIdsSpecification(accountId);
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            account = new Account(accountId, email, firstName, lastName, phoneNumber);
            accountRepository.Add(account);
        }
        else
        {
            account.Update(email, firstName, lastName, phoneNumber);
            accountRepository.Update(account);
        }

        await accountRepository.SaveAsync();

        var accountNotificationPermissionSpecification = new GetAccountNotificationPermissionByAccountIdSpecification(accountId);
        var accountNotificationPermissions = accountNotificationPermissionRepository.GetAll(accountNotificationPermissionSpecification).ToList();

        foreach (var notification in notifications)
        {
            var permissionExist = accountNotificationPermissions.Any(f => f.NotificationId == notification.NotificationId);
            if (permissionExist) continue;

            var classifiedAdNotificationSetting = new AccountNotificationPermission(accountId, notification.NotificationId, true, true);
            accountNotificationPermissionRepository.Add(classifiedAdNotificationSetting);
        }

        await accountNotificationPermissionRepository.SaveAsync();
    }
}

public class CreateAccountNotificationPermissionsConsumerDefinition : ConsumerDefinition<CreateAccountNotificationPermissionsConsumer>
{
    public CreateAccountNotificationPermissionsConsumerDefinition()
    {
        EndpointName = "notification_account_creation_defaults";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<CreateAccountNotificationPermissionsConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}