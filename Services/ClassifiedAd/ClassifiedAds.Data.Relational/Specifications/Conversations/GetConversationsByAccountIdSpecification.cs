using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Conversations;

public sealed class GetConversationsByAccountIdSpecification : BaseSpecification<Conversation>
{
    public GetConversationsByAccountIdSpecification(Guid accountId, params string[] includes)
    {
        Criteria = conversation => (conversation.FromId == accountId ||
                                   conversation.ClassifiedAdAccountId == accountId)
                                   && conversation.ModifiedUtc != null
                                   && !EF.Functions.JsonExists(conversation.DeletedForAccountIds,
                                       accountId.ToString());

        ApplyOrderByDescending(conversation => conversation.ModifiedUtc.Value);

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}