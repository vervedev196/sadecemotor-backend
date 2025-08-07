using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class MessageRepository(ApplicationDbContext dbContext)
    : GenericRepository<ApplicationDbContext, Message>(dbContext), IMessageRepository
{
    public Dictionary<Guid, int> GetConversationUnReadCounts(Guid accountId)
    {
        var result = dbContext.Messages.Where(w => w.SenderId != accountId && !w.HasRead)
            .GroupBy(g => g.ConversationId).ToDictionary(x => x.Key, x => x.Count());

        return result;
    }

    public Dictionary<Guid, int> GetConversationCounts(List<Guid> classifiedAdIds)
    {
        var result = dbContext.Messages
            .Where(m => classifiedAdIds.Contains(m.Conversation.ClassifiedAdId))
            .GroupBy(m => m.Conversation.ClassifiedAdId)
            .ToDictionary(g => g.Key, g => g.Count());

        return result;
    }
}