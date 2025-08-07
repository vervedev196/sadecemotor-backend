using ClassifiedAds.Consumer.Exceptions;
using ClassifiedAds.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.ClassifiedAds;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class GetClassifiedAdSummaryConsumer(IElasticClassifiedAdRepository elasticClassifiedAdRepository) : IConsumer<GetClassifiedAdSummaryEvent>
{
    public async Task Consume(ConsumeContext<GetClassifiedAdSummaryEvent> context)
    {
        var classifiedAd = elasticClassifiedAdRepository.GetById(context.Message.ClassifiedAdId);

        if (classifiedAd == null)
        {
            throw new DatabaseException($"ClassifiedAdId: {context.Message.ClassifiedAdId} not found.");
        }

        if (context.RequestId is not null)
        {
            await context.RespondAsync(new ClassifiedAdSummary(
                classifiedAd.Id,
                classifiedAd.CustomerId,
                classifiedAd.ClassifiedAdNumber,
                classifiedAd.Title,
                classifiedAd.Price,
                classifiedAd.ClassifiedAdPriceHistories.MaxBy(o => o.Date)?.Price,
                classifiedAd.Currency,
                classifiedAd.Media?.Find(f => f.IsCover)?.Url ?? classifiedAd.Media?.FirstOrDefault()?.Url,
                classifiedAd.City?.Name,
                classifiedAd.ApprovedAt,
                classifiedAd.FeaturedMetadata?.Select(s => s.MetadataValue ?? s.Text).ToList(),
                classifiedAd.Slug
            ));
        }
    }
}

public class GetClassifiedAdSummaryConsumerDefinition : ConsumerDefinition<GetClassifiedAdSummaryConsumer>
{
    public GetClassifiedAdSummaryConsumerDefinition()
    {
        EndpointName = "request_classified_ad_summary";
        ConcurrentMessageLimit = 10;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<GetClassifiedAdSummaryConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}