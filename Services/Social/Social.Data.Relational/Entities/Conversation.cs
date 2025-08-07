using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class Conversation : IEntity
{
    public Guid ConversationId { get; protected set; }
    public Guid FromAccountId { get; protected set; }
    public string? FromUserName { get; protected set; }
    public string? FromFullName { get; protected set; }
    public string? FromImageUrl { get; protected set; }
    public Guid ToAccountId { get; protected set; }
    public string? ToUserName { get; protected set; }
    public string? ToFullName { get; protected set; }
    public string? ToImageUrl { get; protected set; }
    public DateTime? LastActivityUtc { get; protected set; }
    public DateTime? FromLastDeletedUtc { get; protected set; }
    public DateTime? ToLastDeletedUtc { get; protected set; }
    public DateTime? ClosedUtc { get; protected set; }
    public Guid? ClosedBy { get; protected set; }


    public virtual ICollection<ConversationMessage> Messages { get; set; }

    private Conversation()
    {
    }

    public Conversation(Guid fromAccountId, string fromUserName, string fromFullName, string fromImageUrl, Guid toAccountId, string toUserName, string toFullName, string toImageUrl)
    {
        ConversationId = Guid.NewGuid();
        FromAccountId = fromAccountId;
        FromUserName = fromUserName;
        FromFullName = fromFullName;
        FromImageUrl = fromImageUrl;
        ToAccountId = toAccountId;
        ToUserName = toUserName;
        ToFullName = toFullName;
        ToImageUrl = toImageUrl;
    }


    public Conversation(Guid conversationId, Guid fromAccountId, string fromUserName, string fromFullName, string fromImageUrl, Guid toAccountId, string toUserName, string toFullName, string toImageUrl)
    {
        ConversationId = conversationId;
        FromAccountId = fromAccountId;
        FromUserName = fromUserName;
        FromFullName = fromFullName;
        FromImageUrl = fromImageUrl;
        ToAccountId = toAccountId;
        ToUserName = toUserName;
        ToFullName = toFullName;
        ToImageUrl = toImageUrl;
    }

    public void DeleteFromMessage()
    {
        FromLastDeletedUtc = DateTime.UtcNow;
    }

    public void DeleteToMessage()
    {
        ToLastDeletedUtc = DateTime.UtcNow;
    }
    
    public void ChangeLastActivity()
    {
        LastActivityUtc = DateTime.UtcNow;
    }

    public void Close(Guid closedBy)
    {
        ClosedBy = closedBy;
        ClosedUtc = DateTime.UtcNow;
    }
    
    public void ChangeFromAccountInformation(string? fullName, string? imageUrl)
    {
        FromFullName = fullName;
        FromImageUrl = imageUrl;
    }
    
    public void ChangeToAccountInformation(string? fullName, string? imageUrl)
    {
        ToFullName = fullName;
        ToImageUrl = imageUrl;
    }
}