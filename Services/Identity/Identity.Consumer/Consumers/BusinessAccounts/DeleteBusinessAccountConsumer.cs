using Identity.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.BusinessAccounts;

namespace Identity.Consumer.Consumers.BusinessAccounts;

public class DeleteBusinessAccountConsumer(IElasticBusinessAccountRepository elasticAccountRepository) : IConsumer<BusinessAccountDeletedEvent>
{
    public Task Consume(ConsumeContext<BusinessAccountDeletedEvent> context)
    {
        elasticAccountRepository.Delete(context.Message.AccountId);
        return Task.CompletedTask;
    }
}

public class DeleteBusinessAccountConsumerDefinition : ConsumerDefinition<DeleteBusinessAccountConsumer>
{
    public DeleteBusinessAccountConsumerDefinition()
    {
        EndpointName = "delete_business_account";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeleteBusinessAccountConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}