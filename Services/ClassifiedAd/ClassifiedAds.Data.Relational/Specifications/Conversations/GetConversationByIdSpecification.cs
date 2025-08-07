using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Conversations;

public sealed class GetConversationByIdSpecification : BaseSpecification<Conversation>
{
    public GetConversationByIdSpecification(Guid conversationId, Guid accountId, params string[] includes)
    {
        Criteria = conversation => conversation.ConversationId == conversationId
                                   && (conversation.FromId == accountId ||
                                       conversation.ClassifiedAdAccountId == accountId)
                                   && !EF.Functions.JsonExists(conversation.DeletedForAccountIds,
                                       accountId.ToString());

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}