using SadeceMotor.Shared.Enums;

namespace Notifications.API.Features.AccountNotification.GetAllByGrouping;

public class GetAllByGroupingNotificationsResponse
{
    public List<GetAllByGroupingNotificationsDatum> Notifications { get; set; }
    public DateTime? Date { get; set; }
}

public class GetAllByGroupingNotificationsDatum
{
    public Guid Id { get; set; }
    public NotificationType NotificationType { get; set; }
    public string? Title { get; protected set; }
    public string? Body { get; protected set; }
    public GetAllByGroupingNotificationsClassifiedAd? Listing { get; set; }
    public GetAllByGroupingNotificationsConversationMessage? Message { get; set; }
    public GetAllByGroupingNotificationsSocialMessage? Social { get; set; }
    public DateTime? SentDate { get; set; }
}

public class GetAllByGroupingNotificationsClassifiedAd
{
    public Guid Id { get; set; }
    public int ListingNumber { get; set; }
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public decimal? OldPrice { get; set; }
    public string? Currency { get; set; }
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
    public DateTime ApprovedAt { get; set; }
    public List<string>? Metadata { get; set; }
}

public class GetAllByGroupingNotificationsConversationMessage
{
    public Guid ConversationId { get; set; }
    public string? SenderName { get; set; }
    public string? Message { get; set; }
}

public class GetAllByGroupingNotificationsSocialMessage
{
    public Guid Id { get; set; }
    public string? ProfilePicture { get; set; }
}