using ClassifiedAds.Consumer.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Entities;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class IncreaseImpressionCountConsumer(IClassifiedAdRepository classifiedAdRepository, IElasticClassifiedAdRepository elasticClassifiedAdRepository, IBus bus) 
    : IConsumer<ClassifiedAdViewedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdViewedEvent> context)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(context.Message.ClassifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new DatabaseException($"ClassifiedAdId: {context.Message.ClassifiedAdId} not found.");
        }

        classifiedAd.IncreaseImpressionCount();
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync();

        var elasticClassifiedAd = elasticClassifiedAdRepository.GetById(classifiedAd.ClassifiedAdId);
        elasticClassifiedAd.ViewCounts ??= new ViewCounts();
        elasticClassifiedAd.ViewCounts.DetailViewCount = classifiedAd.ImpressionCount;
        
        elasticClassifiedAdRepository.Update(elasticClassifiedAd);

        if(classifiedAd.ImpressionCount % 50 == 0)
        {
            await bus.Publish(new ClassifiedAdViewCountEvent(classifiedAd.ImpressionCount, NotificationType.ClassifiedAdViewCount, classifiedAd.ClassifiedAdId, classifiedAd.CustomerId));
        }
    }
}

public class IncreaseImpressionCountConsumerDefinition : ConsumerDefinition<IncreaseImpressionCountConsumer>
{
    public IncreaseImpressionCountConsumerDefinition()
    {
        EndpointName = "classified_ad_increase_impression_count";
        ConcurrentMessageLimit = 1;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<IncreaseImpressionCountConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}