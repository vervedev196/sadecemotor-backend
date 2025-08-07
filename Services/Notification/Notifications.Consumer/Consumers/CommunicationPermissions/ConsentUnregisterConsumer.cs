using MassTransit;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunicationPermissions;
using SadeceMotor.Shared.Contracts.CommunicationPermission;

namespace Notifications.Consumer.Consumers.CommunicationPermissions;

public class ConsentUnregisterConsumer(ILogger<ConsentUnregisterConsumer> logger, ICommunicationPermissionRepository permissionRepository)
    : IConsumer<UnRegisterConsentEvent>
{
    public async Task Consume(ConsumeContext<UnRegisterConsentEvent> context)
    {
        try
        {
            var request = context.Message;

            var permissions = permissionRepository.GetAll(new GetCommunicationPermissionBySourceSpecification(request.SourceType, request.sourceId)).ToList();
            if (permissions.Count == 0)
            {
                return;
            }

            foreach (var permission in permissions)
            {
                if (request.emailConsented != null)
                {
                    permission.SetEmailConsent(request.emailConsented.GetValueOrDefault());
                }

                if (request.phoneNumberConsented != null)
                {
                    permission.SetPhoneConsent(request.phoneNumberConsented.GetValueOrDefault());
                }
            
                permissionRepository.Update(permission);
            }
            
            await permissionRepository.SaveAsync(context.CancellationToken);
        }
        catch (Exception e)
        {
            logger.LogError("{@Exception}", e);
        }
    }
}

public class ConsentUnregisterConsumerDefinition : ConsumerDefinition<ConsentUnregisterConsumer>
{
    public ConsentUnregisterConsumerDefinition()
    {
        EndpointName = "unregister_consent";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ConsentUnregisterConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}