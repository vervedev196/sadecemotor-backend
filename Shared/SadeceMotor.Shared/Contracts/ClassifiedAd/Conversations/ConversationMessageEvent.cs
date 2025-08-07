using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Enums;

namespace SadeceMotor.Shared.Contracts.ClassifiedAd.Conversations;

public record ConversationMessageEvent(NotificationType NotificationType, Guid ConversationId, Guid AccountId, Guid SenderId, Guid ClassifiedAdId , string Message) : INotificationBaseEvent{};