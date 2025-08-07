namespace ClassifiedAds.API.Features.Conversations.GetMessages;

public class GetMessageByConversationIdResponse
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public string Body { get; set; }
    public bool HasRead { get; set; }
    public DateTime CreatedAt { get; set; }
}