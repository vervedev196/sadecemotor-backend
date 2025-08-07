namespace SadeceMotor.Shared.Contracts.Social.Conversations;

public record ConversationMessageReceived(Guid From, Guid To, string FromFullName, string FromImageUrl);