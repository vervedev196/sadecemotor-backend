using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Conversations;

public sealed class GetConversationByAccountIdSpecification : BaseSpecification<Conversation>
{
    public GetConversationByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = conversation => conversation.FromAccountId == accountId || conversation.ToAccountId == accountId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}