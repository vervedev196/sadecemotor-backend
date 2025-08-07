using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace ClassifiedAds.Data.Relational.Entities;

public class Message : Entity
{
    public Guid MessageId { get; protected set; }
    public Guid ConversationId { get; protected set; }
    public Guid SenderId { get; protected set; }
    public string Body { get; protected set; }
    public bool HasRead { get; protected set; }
    public List<string> DeletedForAccountIds { get; protected set; }
    
    public virtual Conversation Conversation { get; protected set; }

    private Message()
    {
    }

    public Message(Guid conversationId, Guid senderId, string body, string? createdBy = null)
    {
        MessageId = Guid.NewGuid();
        ConversationId = conversationId;
        SenderId = senderId;
        Body = body;
        DeletedForAccountIds = new List<string>();

        CreatedBy = createdBy ?? "system";
        CreatedUtc = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        HasRead = true;

        ModifiedBy = "System";
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void MarkAsDeleted(Guid accountId)
    {
        if (!DeletedForAccountIds.Contains(accountId.ToString()))
        {
            DeletedForAccountIds.Add(accountId.ToString());
        }
    }

    public void Delete(string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}