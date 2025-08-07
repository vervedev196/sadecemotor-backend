using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Conversations;

public sealed class GetAllConversationsByAccountIdSpecification : BaseSpecification<Conversation>
{
    public GetAllConversationsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = conversation => (conversation.FromId == accountId || conversation.ClassifiedAdAccountId == accountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}