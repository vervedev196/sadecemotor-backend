using MassTransit;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunicationPermissions;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Notifications.Consumer.Consumers.CommunicationPermissions;

public class SendWaitingIysConsentsConsumer(ICommunicationPermissionRepository permissionRepository,IJetIYSCommunicationPermission service, ILogger<SendWaitingIysConsentsConsumer> logger) : IConsumer<SendWaitingIysConsentsEvent>
{
    public async Task Consume(ConsumeContext<SendWaitingIysConsentsEvent> context)
    {
        logger.LogInformation("SendWaitingIysConsentsConsumer started working");

        var waitingPermissions = permissionRepository.GetAll(new GetCommunicationPermissionSpecification()).ToList();

        logger.LogInformation("SendWaitingIysConsentsConsumer found {Count} permissions to send", waitingPermissions.Count);
        
        var sentConsent = 0;
        foreach (var permission in waitingPermissions)
        {
            //send email consent
            if (!string.IsNullOrEmpty(permission.Email))
            {
                var transId = await RegisterIysEmail(service, permission, logger);
                sentConsent++;
                if (transId != null)
                {
                    permission.SetEmailTransaction(transId);
                }
            }
            //send sms consent
            if (!string.IsNullOrEmpty(permission.PhoneNumber))
            {
                var transId = await RegisterIysMesaj(service, permission, logger); 
                sentConsent++;
                if (transId != null)
                {
                    permission.SetPhoneNumberTransactionId(transId);
                }
            }
                    
            permission.MarkAsChecked();
            permissionRepository.Update(permission);
        }

        await permissionRepository.SaveAsync();
        logger.LogInformation("SendWaitingIysConsentsConsumer sent {SentConsent} permissions", sentConsent);

        
    }
    
    private async Task<string?> RegisterIysEmail(IJetIYSCommunicationPermission iysService, CommunicationPermission permission, ILogger<SendWaitingIysConsentsConsumer> logger)
    {
        try
        {
            var iysResult = await iysService.Register(new ConsentsRequest
            {
                Status = permission.EmailConsented.GetValueOrDefault(false) ? ConsentStatusTypes.ONAY : ConsentStatusTypes.RET,
                Recipient = permission.Email,
                ConsentDate = permission.CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                RecipientType = permission.AccountType == AccountType.Personal ? ConsentRecipientTypes.BIREYSEL : ConsentRecipientTypes.TACIR,
                Source = ConsentSourceTypes.HS_WEB,
                ReferenceId = permission.SourceId.ToString(),
                Type = ConsentChannelType.EPOSTA
            });
            return iysResult?.TransactionId;
        }
        catch (Exception e)
        {
            logger.LogError("IYS RegisterIysEmail Service Error {Message}", e.Message);
            return null;
        }
    }

    private async Task<string?> RegisterIysMesaj(IJetIYSCommunicationPermission iysService, CommunicationPermission permission, ILogger<SendWaitingIysConsentsConsumer> logger)
    {
        try
        {
            var iysResult = await iysService.Register(new ConsentsRequest
            {
                Status = permission.PhoneNumberConsented.GetValueOrDefault(false) ? ConsentStatusTypes.ONAY : ConsentStatusTypes.RET,
                Recipient = permission.PhoneNumber,
                ConsentDate = permission.CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                RecipientType = permission.AccountType == AccountType.Personal ? ConsentRecipientTypes.BIREYSEL : ConsentRecipientTypes.TACIR,
                Source = ConsentSourceTypes.HS_WEB,
                ReferenceId = permission.SourceId.ToString(),
                Type = ConsentChannelType.MESAJ
            });
            return iysResult?.TransactionId;

        }
        catch (Exception e)
        {
            logger.LogError("IYS RegisterIysMesaj Service Error {Message}", e.Message);
            return null;
        }
        
    }

}



public class SendWaitingIysConsentsConsumerDefinition : ConsumerDefinition<SendWaitingIysConsentsConsumer>
{
    public SendWaitingIysConsentsConsumerDefinition()
    {
        EndpointName = "request_send_waiting_iys_consent";
        ConcurrentMessageLimit = 5;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<SendWaitingIysConsentsConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}