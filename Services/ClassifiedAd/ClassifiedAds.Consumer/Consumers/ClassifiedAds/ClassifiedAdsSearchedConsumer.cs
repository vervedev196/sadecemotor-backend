using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.ClassifiedAd.Search;

namespace ClassifiedAds.Consumer.Consumers.ClassifiedAds;

public class ClassifiedAdsSearchedConsumer(IClassifiedAdSearchRepository searchRepository) : IConsumer<ClassifiedAdsSearchedEvent>
{
    public async Task Consume(ConsumeContext<ClassifiedAdsSearchedEvent> context)
    {
        var search = new ClassifiedAdSearch(context.Message.AccountId, context.Message.SearchTerm);
        
        searchRepository.Add(search);

        await searchRepository.SaveAsync();
    }
}

public class ClassifiedAdsSearchedConsumerDefinition : ConsumerDefinition<ClassifiedAdsSearchedConsumer>
{
    public ClassifiedAdsSearchedConsumerDefinition()
    {
        EndpointName = "classified_ad_search_log";
        ConcurrentMessageLimit = 50;
    }

    protected void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator,
        IConsumerConfigurator<ClassifiedAdsSearchedEvent> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000, 2000));
    }
}