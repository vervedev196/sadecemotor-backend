using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.Data.Relational.Entities;

public class ConversationComplain : IEntity
{
    public Guid ConversationComplainId { get; set; }
    public Guid ComplainerId { get; set; }
    public Guid ConversationId { get; set; }
    public string Reason { get; set; }
    public DateTime ComplainedAt { get; set; }

    private ConversationComplain()
    {
    }

    public ConversationComplain(Guid complainerId, Guid conversationId, string reason)
    {
        ConversationComplainId = Guid.NewGuid();
        ConversationId = conversationId;
        ComplainerId = complainerId;
        Reason = reason;

        ComplainedAt = DateTime.UtcNow;
    }
}