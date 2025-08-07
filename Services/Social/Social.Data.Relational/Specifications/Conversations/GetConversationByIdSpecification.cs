using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Conversations;

public sealed class GetConversationByIdSpecification : BaseSpecification<Conversation>
{
    public GetConversationByIdSpecification(Guid conversationId, params string[] includes)
    {
        Criteria = conversation => conversation.ConversationId == conversationId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}