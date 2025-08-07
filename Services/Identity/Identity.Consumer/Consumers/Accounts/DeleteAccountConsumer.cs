using Identity.Data.ElasticSearch.Interfaces;
using MassTransit;
using SadeceMotor.Shared.Contracts.Identity.Accounts;

namespace Identity.Consumer.Consumers.Accounts;

public class DeleteAccountConsumer(IElasticAccountRepository elasticAccountRepository):IConsumer<AccountDeletedEvent>
{
    public Task Consume(ConsumeContext<AccountDeletedEvent> context)
    {
        elasticAccountRepository.Delete(context.Message.AccountId);
        return Task.CompletedTask;
    }
}

public class DeleteAccountConsumerDefinition : ConsumerDefinition<DeleteAccountConsumer>
{
    public DeleteAccountConsumerDefinition()
    {
        EndpointName = "delete_account";
        ConcurrentMessageLimit = 20;
    }

    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<DeleteAccountConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Intervals(500, 1000));
    }
}