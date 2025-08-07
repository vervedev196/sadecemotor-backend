using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Events;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Consumer.Consumers.Events;

public class DeleteEventConsumer(IElasticEventRepository elasticEventRepository) : IConsumer<EventDeleted>
{
    public Task Consume(ConsumeContext<EventDeleted> context)
    {
        elasticEventRepository.Delete(context.Message.EventId);
        
        return Task.CompletedTask;
    }
}

public class DeleteEventConsumerDefinition : ConsumerDefinition<DeleteEventConsumer>
{
    public DeleteEventConsumerDefinition()
    {
        EndpointName = "delete_event";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeleteEventConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}