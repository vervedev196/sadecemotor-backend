using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class ClassifiedAdSeenFromDiscoveryConsumer(IClassifiedAdRepository classifiedAdRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository)
    : IConsumer<ClassifiedAdSeenFromDiscoveryEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdSeenFromDiscoveryEvent> context)
    {
        var specification = new GetClassifiedAdByIdSpecification(context.Message.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(specification);

        if (classifiedAd == null)
        {
            return;
        }
        
        classifiedAd.IncreaseExploreCount();
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync(context.CancellationToken);

        await context.Publish(new ClassifiedAdEsSeedEvent(context.Message.ClassifiedAdId), context.CancellationToken);

    }
}

public class ClassifiedAdSeenFromDiscoveryConsumerDefinition : ConsumerDefinition<ClassifiedAdSeenFromDiscoveryConsumer>
{
    public ClassifiedAdSeenFromDiscoveryConsumerDefinition()
    {
        EndpointName = "classified_ad_seen_from_discovery";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ClassifiedAdSeenFromDiscoveryConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}