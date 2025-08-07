using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class ConversationComplain : Entity
{
    public Guid ConversationComplainId { get; protected set; }
    public Guid ConversationId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string Reason { get; protected set; }
    public ComplainStatusType Status { get; protected set; }
    
    
    public Conversation Conversation { get; protected set; }

    public ConversationComplain()
    {
    }

    public ConversationComplain(Guid conversationId, Guid accountId, string reason, string createdBy)
    {
        ConversationComplainId = Guid.NewGuid();
        ConversationId = conversationId;
        AccountId = accountId;
        Reason = reason;
        Status = ComplainStatusType.Waiting;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}