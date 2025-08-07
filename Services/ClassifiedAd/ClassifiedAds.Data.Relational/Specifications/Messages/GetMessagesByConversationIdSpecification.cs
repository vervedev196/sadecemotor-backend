using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Specifications.Messages;

public sealed class GetMessagesByConversationIdSpecification : BaseSpecification<Message>
{
    public GetMessagesByConversationIdSpecification(Guid accountId, Guid conversationId, int pageIndex = 0, int pageSize = 10, params string[] includes)
    {
        var deletedAccountId = accountId.ToString();
        Criteria = message => message.ConversationId == conversationId && !EF.Functions.JsonExists(message.DeletedForAccountIds,
            accountId.ToString());
        
        ApplyNoTrack(true);
        ApplyPaging(pageIndex, pageSize);
        ApplyOrderByDescending(message => message.CreatedUtc);
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}