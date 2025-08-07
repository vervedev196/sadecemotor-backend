using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.ConversationMessages;

public sealed class GetConversationMessagesByConversationIdSpecification : BaseSpecification<ConversationMessage>
{
    public GetConversationMessagesByConversationIdSpecification(Guid conversationId, DateTime startDate, DateTime endDate, params string[] includes)
    {
        Criteria = message => message.ConversationId == conversationId && 
                              message.CreatedUtc >= startDate && 
                              message.CreatedUtc <= endDate;
        
        ApplyOrderBy(message => message.CreatedUtc);
        ApplyNoTrack(true);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}