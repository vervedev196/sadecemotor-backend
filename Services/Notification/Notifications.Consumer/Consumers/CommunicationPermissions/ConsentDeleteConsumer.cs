using MassTransit;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunicationPermissions;
using SadeceMotor.Shared.Contracts.CommunicationPermission;

namespace Notifications.Consumer.Consumers.CommunicationPermissions;

public class ConsentDeleteConsumer(ILogger<ConsentDeleteConsumer> logger, ICommunicationPermissionRepository permissionRepository)
    : IConsumer<DeleteConsentEvent>
{
    public async Task Consume(ConsumeContext<DeleteConsentEvent> context)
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
                permission.Delete();
            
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


public class ConsentDeleteConsumerDefinition : ConsumerDefinition<ConsentDeleteConsumer>
{
    public ConsentDeleteConsumerDefinition()
    {
        EndpointName = "request_delete_consent";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ConsentDeleteConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}