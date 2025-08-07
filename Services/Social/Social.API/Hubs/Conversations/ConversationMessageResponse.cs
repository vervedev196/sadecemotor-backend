namespace Social.API.Hubs.Conversations;

public class ConversationMessageResponse
{
    public Guid ConversationMessageId { get; set; }
    public Guid ConversationId { get; set; }
    public Guid FromAccountId { get; set; }
    public Guid ToAccountId { get; set; }
    public string? Message { get; set; }
    public bool Read { get; set; }
    public DateTime? ReadUtc { get; set; }
    public DateTime CreatedUtc { get; set; }
}