using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Specifications.Conversations;

public sealed class GetConversationByAccountsSpecification : BaseSpecification<Conversation>
{
    public GetConversationByAccountsSpecification(Guid fromAccountId, Guid toAccountId, params string[] includes)
    {
        Criteria = conversation => (conversation.FromAccountId == fromAccountId && conversation.ToAccountId == toAccountId) ||
                                   (conversation.FromAccountId == toAccountId && conversation.ToAccountId == fromAccountId);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}