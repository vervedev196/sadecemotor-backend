using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Entities;

public class AccountNotification : Entity
{
    public Guid AccountNotificationId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public NotificationModuleType NotificationModule { get; protected set; }
    public NotificationType NotificationType { get; protected set; }
    public NotificationTargetType NotificationTarget { get; protected set; }
    public string? Title { get; protected set; }
    public string? Body { get; protected set; }
    public ClassifiedAdObject? ClassifiedAdData { get; protected set; }
    public ConversationMessageObject? ConversationMessageData { get; protected set; }
    public SocialMessageObject? SocialMessageData { get; protected set; }
    public DateTime? SentDate { get; protected set; }
    public bool IsRead { get; protected set; }

    private AccountNotification()
    {
    }

    public AccountNotification(Guid accountId, NotificationModuleType notificationModule,
        NotificationType notificationType, NotificationTargetType notificationTarget, string title, string body)
    {
        AccountNotificationId = Guid.NewGuid();
        AccountId = accountId;
        NotificationModule = notificationModule;
        NotificationType = notificationType;
        NotificationTarget = notificationTarget;
        Title = title;
        Body = body;
        SentDate = DateTime.UtcNow;
        IsRead = false;
    }
    
    public AccountNotification(Guid accountId, NotificationModuleType notificationModule,
        NotificationType notificationType, NotificationTargetType notificationTarget, string title, string body,
        ClassifiedAdObject? data) : this(accountId, notificationModule, notificationType, notificationTarget, title, body)
    {
        ClassifiedAdData = data;
    }
    
    public AccountNotification(Guid accountId, NotificationModuleType notificationModule,
        NotificationType notificationType, NotificationTargetType notificationTarget, string title, string body,
        ConversationMessageObject? data) : this(accountId, notificationModule, notificationType, notificationTarget, title, body)
    {
        ConversationMessageData = data;
    }
    
    public AccountNotification(Guid accountId, NotificationModuleType notificationModule,
        NotificationType notificationType, NotificationTargetType notificationTarget, string title, string body,
        SocialMessageObject? data) : this(accountId, notificationModule, notificationType, notificationTarget, title, body)
    {
        SocialMessageData = data;
    }
    
    public void ChangeReadStatus(bool isRead)
    {
        IsRead = isRead;
    }
}

public class ClassifiedAdObject
{
    public Guid ClassifiedAdId { get; set; }
    public int ListingNumber { get; set; }
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public decimal? OldPrice { get; set; }
    public string? Currency { get; set; }
    public string? ImageUrl { get; set; }
    public string? Location { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<string?>? Metadata { get; set; }
}

public class ConversationMessageObject : INotificationData
{
    public Guid ConversationId { get; set; }
    public string? SenderName { get; set; }
    public string? Message { get; set; }
}

public class SocialMessageObject : INotificationData
{
    public Guid Id { get; set; }
    public string? ProfilePicture { get; set; }
}