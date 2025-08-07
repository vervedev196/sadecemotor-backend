using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Models;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IConversationRepository : IGenericRepository<Conversation>
{
    Dictionary<Guid, int> GetConversationCounts(List<Guid> classifiedAdIds);
    List<ConversationClassifiedAd> GetConversationClassifiedAds(List<Guid> conversationIds);
}