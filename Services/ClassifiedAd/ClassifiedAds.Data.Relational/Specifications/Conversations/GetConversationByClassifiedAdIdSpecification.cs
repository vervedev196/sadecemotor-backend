using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Conversations;

public sealed class GetConversationByClassifiedAdIdSpecification : BaseSpecification<Conversation>
{
    public GetConversationByClassifiedAdIdSpecification(Guid classifiedAdId, Guid accountId, params string[] includes)
    {
        Criteria = conversation => conversation.ClassifiedAdId == classifiedAdId && (conversation.FromId == accountId ||
            conversation.ClassifiedAdAccountId == accountId);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}