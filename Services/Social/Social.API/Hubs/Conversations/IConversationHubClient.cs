using Social.Data.Relational.Entities;

namespace Social.API.Hubs.Conversations;

public interface IConversationHubClient
{
    Task MessageSent(Guid to, Guid conversationId, Guid messageId, string message);
    Task NewMessageReceived(Guid from, Guid conversationId, Guid messageId, string message);
    Task MessageReadReceived(Guid to, Guid messageId);
    Task ConversationsReceived(List<ConversationResponse> conversations);
    Task NewConversationReceived(Conversation conversation);
    Task ConversationReceived(List<ConversationMessageResponse>? messages, DateTime startDate, DateTime endDate, DateTime? lastMessageDate);
    Task ConversationDeleted(Guid conversationId);
    Task ConversationComplained(Guid conversationId);
    Task MessageCannotSent(Guid to, string message);
    Task GetConversationByAccountIdReceived(Guid conversationId);
}