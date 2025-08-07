using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.ConversationComplains;

public sealed class GetConversationComplainByConversationIdSpecification : BaseSpecification<ConversationComplain>
{
    public GetConversationComplainByConversationIdSpecification(Guid conversationId, Guid complainerId, params string[] includes)
    {
        Criteria = complain => complain.ConversationId == conversationId &&
                               complain.ComplainerId == complainerId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}