using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Communities;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Consumer.Consumers.Communities;

public class DeleteCommunityConsumer(IElasticCommunityRepository elasticCommunityRepository) : IConsumer<CommunityDeleted>
{
    public Task Consume(ConsumeContext<CommunityDeleted> context)
    {
        elasticCommunityRepository.Delete(context.Message.CommunityId);
        
        return Task.CompletedTask;
    }
}

public class DeleteCommunityConsumerDefinition : ConsumerDefinition<DeleteCommunityConsumer>
{
    public DeleteCommunityConsumerDefinition()
    {
        EndpointName = "delete_community";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeleteCommunityConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}