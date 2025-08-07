namespace ClassifiedAds.API.Features.Conversations.SendMessage;

public class SendMessageResponse
{
    public Guid MessageId { get; set; }
    public Guid ConversationId { get; set; }
    public Guid SenderId { get; set; }
    public string Message { get; set; }
}