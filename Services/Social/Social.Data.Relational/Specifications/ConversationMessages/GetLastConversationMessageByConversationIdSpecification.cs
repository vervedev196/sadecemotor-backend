using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.ConversationMessages;

public sealed class GetLastConversationMessageByConversationIdSpecification : BaseSpecification<ConversationMessage>
{
    public GetLastConversationMessageByConversationIdSpecification(Guid conversationId, DateTime startDate, params string[] includes)
    {
        Criteria = message => message.ConversationId == conversationId &&
                              message.CreatedUtc < startDate;
        
        ApplyOrderByDescending(message => message.CreatedUtc);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}