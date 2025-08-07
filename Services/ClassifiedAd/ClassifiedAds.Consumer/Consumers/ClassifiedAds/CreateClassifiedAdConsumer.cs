using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class CreateClassifiedAdConsumer(
    IBus bus) : IConsumer<ClassifiedAdCreatedEvent>
{
    public Task Consume(ConsumeContext<ClassifiedAdCreatedEvent> context)
    {
        return bus.Publish(new ClassifiedAdUpdatedEvent(context.Message.NotificationType, context.Message.ClassifiedAdId,
            context.Message.AccountId));
    }
}

public class CreateClassifiedAdConsumerDefinition : ConsumerDefinition<CreateClassifiedAdConsumer>
{
    public CreateClassifiedAdConsumerDefinition()
    {
        EndpointName = "create_classified_ad";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<CreateClassifiedAdConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}