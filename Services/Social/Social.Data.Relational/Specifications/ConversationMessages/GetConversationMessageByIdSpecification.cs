using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.ConversationMessages;

public sealed class GetConversationMessageByIdSpecification : BaseSpecification<ConversationMessage>
{
    public GetConversationMessageByIdSpecification(Guid conversationMessageId, params string[] includes)
    {
        Criteria = message => message.ConversationMessageId == conversationMessageId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}