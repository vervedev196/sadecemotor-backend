using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Models;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Repositories;

public class ConversationRepository(ApplicationDbContext dbContext)
    : GenericRepository<ApplicationDbContext, Conversation>(dbContext), IConversationRepository
{
    public Dictionary<Guid, int> GetConversationCounts(List<Guid> classifiedAdIds)
    {
        var result = dbContext.Conversations.Where(w => classifiedAdIds.Contains(w.ClassifiedAdId))
            .GroupBy(x => x.ClassifiedAdId).ToDictionary(x => x.Key, x => x.Count());

        return result;
    }
    
    public List<ConversationClassifiedAd> GetConversationClassifiedAds(List<Guid> conversationIds)
    {
        var result = dbContext.Conversations.Include(i => i.ClassifiedAd).Where(w => conversationIds.Contains(w.ConversationId))
            .Select(s => new ConversationClassifiedAd(s.ClassifiedAdId, s.ClassifiedAd.Title, s.ClassifiedAd.Media.FirstOrDefault(f => f.IsCover).Url, string.Join('-',s.ClassifiedAd.Slug,s.ClassifiedAd.ClassifiedAdNumber)))
            .ToList();

        return result;
    }
}