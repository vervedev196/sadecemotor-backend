using MassTransit;
using Social.Consumer.Exceptions;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;
using Social.Data.Relational.Specifications.Conversations;

namespace Social.Consumer.Consumers.Conversations;

public class ConversationConsumer(IConversationRepository conversationRepository, IConversationMessageRepository conversationMessageRepository) : IConsumer<Conversation>
{
    public async Task Consume(ConsumeContext<Conversation> context)
    {
        var conversationTopicSpecification = new GetConversationByAccountIdSpecification(context.Message.ConversationId);
        var conversationTopic = conversationRepository.Get(conversationTopicSpecification);

        if (conversationTopic == null)
        {
            throw new DatabaseException("Conversation not found");
        }
    }
}

public class ConversationConsumerDefinition : ConsumerDefinition<ConversationConsumer>
{
    public ConversationConsumerDefinition()
    {
        EndpointName = "conversation_message_received";
        ConcurrentMessageLimit = 24;
    }
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<ConversationConsumer> consumerConfigurator, IRegistrationContext context)
    {
        endpointConfigurator.UseMessageRetry(retry => retry.Interval(3, TimeSpan.FromSeconds(2)));
    }
}