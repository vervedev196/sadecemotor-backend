using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class ConversationMessage : IEntity
{
    public Guid ConversationMessageId { get; protected set; }
    public Guid ConversationId { get; protected set; }
    public Guid FromAccountId { get; protected set; }
    public Guid ToAccountId { get; protected set; }
    public string? Message { get; protected set; }
    public bool Read { get; protected set; }
    public DateTime? ReadUtc { get; protected set; }
    public DateTime CreatedUtc { get; protected set; }

    public virtual Conversation Conversation { get; set; }

    private ConversationMessage()
    {
    }

    public ConversationMessage(Guid conversationId, Guid fromAccountId, Guid toAccountId, string message)
    {
        ConversationMessageId = Guid.NewGuid();
        ConversationId = conversationId;
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        Message = message;
        Read = false;
        CreatedUtc = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        Read = true;
        ReadUtc = DateTime.UtcNow;
    }
}