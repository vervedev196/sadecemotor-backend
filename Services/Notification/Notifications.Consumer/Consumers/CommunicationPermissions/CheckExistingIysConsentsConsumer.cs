using MassTransit;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunicationPermissions;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Notifications.Consumer.Consumers.CommunicationPermissions;

public class CheckExistingIysConsentsConsumer(
    ICommunicationPermissionRepository permissionRepository,
    IJetIYSCommunicationPermission service,
    ILogger<CheckExistingIysConsentsConsumer> logger) : IConsumer<CheckExistingIysConsentsEvent>
{
    public async Task Consume(ConsumeContext<CheckExistingIysConsentsEvent> context)
    {
        logger.LogInformation("CheckExistingIysConsentsConsumer started checking");

        var waitingPermissions =
            permissionRepository.GetAll(new GetCommunicationPermissionSpecification(true)).ToList();
        logger.LogInformation("CheckExistingIysConsentsConsumer found {Count} permissions to check",
            waitingPermissions.Count);

        var checkedConsent = 0;
        foreach (var permission in waitingPermissions)
        {
            // email check
            if (!string.IsNullOrEmpty(permission.EmailTransactionId))
            {
                var emailCheck = await CheckIYS(service, permission.EmailTransactionId);
                checkedConsent++;
                if (emailCheck != null) permission.SetEmailConsent(emailCheck.GetValueOrDefault());
            }

            //sms check
            if (!string.IsNullOrEmpty(permission.PhoneNumberTransactionId))
            {
                var phoneCheck = await CheckIYS(service, permission.PhoneNumberTransactionId);
                checkedConsent++;
                if (phoneCheck != null) permission.SetPhoneConsent(phoneCheck.GetValueOrDefault());
            }

            permission.MarkAsChecked();
            permissionRepository.Update(permission);
        }

        await permissionRepository.SaveAsync();
        logger.LogInformation("CheckExistingIysConsentsConsumer checked {CheckedConsent} permissions", checkedConsent);
    }


    private async Task<bool?> CheckIYS(IJetIYSCommunicationPermission iysService, string transactionId)
    {
        try
        {
            var report = await iysService.GetReport(transactionId);

            var summary = report?.Result.FirstOrDefault();
            if (summary == null) return null;

            return summary.Status == "success";
        }
        catch (Exception e)
        {
            return null;
        }
    }
}

public class CheckExistingIysConsentsConsumerDefinition : ConsumerDefinition<CheckExistingIysConsentsConsumer>
{
    public CheckExistingIysConsentsConsumerDefinition()
    {
        EndpointName = "request_check_existing_iys_consent";
        ConcurrentMessageLimit = 5;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<CheckExistingIysConsentsConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}