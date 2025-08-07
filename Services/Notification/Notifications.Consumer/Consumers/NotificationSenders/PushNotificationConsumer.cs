using MassTransit;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Interfaces;

namespace Notifications.Consumer.Consumers.NotificationSenders;

public class PushNotificationConsumer(ILogger<PushNotificationConsumer> logger, IPushService pushService)
    : IConsumer<PushNotificationEvent>
{
    public async Task Consume(ConsumeContext<PushNotificationEvent> context)
    {
        try
        {
            await pushService.SendAsync(context.Message.DeviceId, context.Message.Title, context.Message.Body ?? "", context.Message.Url ?? "");
        }
        catch (Exception e)
        {
            logger.LogError("{@Exception}", e);
        }
    }
}

public class PushNotificationConsumerDefinition : ConsumerDefinition<PushNotificationConsumer>
{
    public PushNotificationConsumerDefinition()
    {
        EndpointName = "notification_push_send";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<PushNotificationConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}