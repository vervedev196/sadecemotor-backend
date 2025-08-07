using MassTransit;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using SadeceMotor.Shared.Contracts.CommunicationPermission;

namespace Notifications.Consumer.Consumers.CommunicationPermissions;

public class ConsentRegisterConsumer(ILogger<ConsentRegisterConsumer> logger, ICommunicationPermissionRepository permissionRepository)
    : IConsumer<RegisterConsentEvent>
{
    public async Task Consume(ConsumeContext<RegisterConsentEvent> context)
    {
        try
        {
            var request = context.Message;
            
            var consent = new CommunicationPermission(request.SourceType, request.sourceId, request.accountType);

            if (!string.IsNullOrEmpty(request.email))
            {
                consent.SetEmail(request.email, request.emailConsented.GetValueOrDefault(false));
            }
            
            if (!string.IsNullOrEmpty(request.phoneNumber))
            {
                consent.SetPhoneNumber(request.phoneNumber, request.phoneNumberConsented.GetValueOrDefault(false));
            }
            
            permissionRepository.Add(consent);

            await permissionRepository.SaveAsync(context.CancellationToken);
        }
        catch (Exception e)
        {
            logger.LogError("{@Exception}", e);
        }
    }
}

public class ConsentRegisterConsumerDefinition : ConsumerDefinition<ConsentRegisterConsumer>
{
    public ConsentRegisterConsumerDefinition()
    {
        EndpointName = "register_consent";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ConsentRegisterConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}