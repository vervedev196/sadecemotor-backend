using MassTransit;
using SadeceMotor.Shared.Contracts.Social.Posts;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.Consumer.Consumers.Posts;

public class DeletePostConsumer(IElasticPostRepository elasticPostRepository) : IConsumer<PostDeleted>
{
    public Task Consume(ConsumeContext<PostDeleted> context)
    {
        elasticPostRepository.Delete(context.Message.PostId);
        
        return Task.CompletedTask;
    }
}

public class DeletePostConsumerDefinition : ConsumerDefinition<DeletePostConsumer>
{
    public DeletePostConsumerDefinition()
    {
        EndpointName = "delete_post";
        ConcurrentMessageLimit = 24;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeletePostConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}