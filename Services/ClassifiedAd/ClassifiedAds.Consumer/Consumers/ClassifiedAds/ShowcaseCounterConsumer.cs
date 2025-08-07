using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class ShowcaseCounterConsumer(IElasticClassifiedAdRepository elasticClassifiedAdRepository) : IConsumer<ClassifiedAdPublishedInShowcaseEvent>
{
    public Task Consume(ConsumeContext<ClassifiedAdPublishedInShowcaseEvent> context)
    {
        context.Message.ClassifiedAdIds.ForEach(f =>
        {
            var classifiedAd = elasticClassifiedAdRepository.GetById(f);
            if (classifiedAd == null)
            {
                throw new Exception($"ClassifiedAd not found. Id: {f} (ES)");
            }
            classifiedAd.ViewCounts ??= new ViewCounts();
            classifiedAd.ViewCounts.ShowcaseViewCount++;
            elasticClassifiedAdRepository.Update(classifiedAd);
        });

        return Task.CompletedTask;
    }
}


public class ShowcaseCounterConsumerDefinition : ConsumerDefinition<ShowcaseCounterConsumer>
{
    public ShowcaseCounterConsumerDefinition()
    {
        EndpointName = "classified_ad_published_in_showcase";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ShowcaseCounterConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}