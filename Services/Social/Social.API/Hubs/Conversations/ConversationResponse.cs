namespace Social.API.Hubs.Conversations;

public class ConversationResponse
{
    public Guid ConversationId { get; set; }
    public Guid FromAccountId { get; set; }
    public string? FromUserName { get; set; }
    public string? FromFullName { get; set; }
    public string? FromImageUrl { get; set; }
    public Guid ToAccountId { get; set; }
    public string? ToUserName { get; set; }
    public string? ToFullName { get; set; }
    public string? ToImageUrl { get; set; }
    public DateTime? FromLastDeletedUtc { get; set; }
    public DateTime? ToLastDeletedUtc { get; set; }
    public int UnreadMessageCount { get; set; }
    public DateTime? LastActivityUtc { get; set; }
}