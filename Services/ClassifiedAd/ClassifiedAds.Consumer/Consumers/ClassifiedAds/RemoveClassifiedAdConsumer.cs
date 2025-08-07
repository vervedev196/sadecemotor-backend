using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class RemoveClassifiedAdConsumer(IElasticClassifiedAdRepository elasticClassifiedAdRepository) : IConsumer<ClassifiedAdRemovedEvent>
{
    public Task Consume(ConsumeContext<ClassifiedAdRemovedEvent> context)
    {
        var r = elasticClassifiedAdRepository.Delete(context.Message.ClassifiedAdId);
        return Task.CompletedTask;
    }
}

public class RemoveClassifiedAdConsumerDefinition : ConsumerDefinition<RemoveClassifiedAdConsumer>
{
    public RemoveClassifiedAdConsumerDefinition()
    {
        EndpointName = "classified_ad_remove";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<RemoveClassifiedAdConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}