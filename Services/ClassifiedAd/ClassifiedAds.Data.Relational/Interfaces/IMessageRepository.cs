using ClassifiedAds.Data.Relational.Entities;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Interfaces;

public interface IMessageRepository : IGenericRepository<Message>
{
    Dictionary<Guid, int> GetConversationUnReadCounts(Guid accountId);
    Dictionary<Guid, int> GetConversationCounts(List<Guid> conversationIds);
}