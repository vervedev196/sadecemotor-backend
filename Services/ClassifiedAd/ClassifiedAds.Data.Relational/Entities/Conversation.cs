using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Conversation : Entity
{
    public Guid ConversationId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public Guid ClassifiedAdAccountId { get; protected set; }
    public Guid FromId { get; protected set; }
    public List<string> DeletedForAccountIds { get; protected set; }
    
    public virtual ICollection<Message> Messages { get; protected set; }
    public virtual ClassifiedAd ClassifiedAd { get; protected set; }
    
    private Conversation()
    {
    }

    public Conversation(Guid fromId,  Guid classifiedAdId, Guid classifiedAdAccountId, string? createdBy = null)
    {
        ConversationId = Guid.NewGuid();
        FromId = fromId;
        ClassifiedAdId = classifiedAdId;
        ClassifiedAdAccountId = classifiedAdAccountId;
        DeletedForAccountIds = [];

        CreatedBy = createdBy ?? "System";
        CreatedUtc = DateTime.UtcNow;
    }

    public void SetModifiedDateTime()
    {
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void MarkAsUnDeleted()
    {
        DeletedForAccountIds.Clear();
    }
    public void MarkAsDeleted(Guid accountId)
    {
        if (!DeletedForAccountIds.Contains(accountId.ToString()))
        {
            DeletedForAccountIds.Add(accountId.ToString());
        }
    }
    public void MarkAsUnDeleted(Guid accountId)
    {
        if (DeletedForAccountIds.Contains(accountId.ToString()))
        {
            DeletedForAccountIds.Remove(accountId.ToString());
        }
    }
    
    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}