using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class IncreaseClassifiedListViewConsumer(IElasticClassifiedAdRepository elasticClassifiedAdRepository) : IConsumer<ClassifiedAdListViewedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdListViewedEvent> context)
    {
        if (context.Message.ClassifiedAdIds == null || context.Message.ClassifiedAdIds.Count == 0)
        {
            return;
        }

        foreach (var classifiedAdId in context.Message.ClassifiedAdIds)
        {
            var elasticClassifiedAd = elasticClassifiedAdRepository.GetById(classifiedAdId);
            if (elasticClassifiedAd == null)
            {
                continue;
            }

            elasticClassifiedAd.ViewCounts ??= new ViewCounts();
            if (context.Message.IsBrandView)
            {
                elasticClassifiedAd.ViewCounts.BrandViewCount += 1;
            }
            else if (context.Message.IsCategoryView)
            {
                elasticClassifiedAd.ViewCounts.CategoryViewCount += 1;
            }

            elasticClassifiedAdRepository.Update(elasticClassifiedAd);
        }
    }
}

public class IncreaseClassifiedListViewConsumerDefinition : ConsumerDefinition<IncreaseClassifiedListViewConsumer>
{
    public IncreaseClassifiedListViewConsumerDefinition()
    {
        EndpointName = "classified_ad_increase_list_view";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<IncreaseClassifiedListViewConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}