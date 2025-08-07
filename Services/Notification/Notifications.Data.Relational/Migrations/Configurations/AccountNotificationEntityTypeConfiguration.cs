using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class AccountNotificationEntityTypeConfiguration : IEntityTypeConfiguration<AccountNotification>
{
    public void Configure(EntityTypeBuilder<AccountNotification> builder)
    {
        builder.ToTable("account_notification");
        builder.HasKey(notification => notification.AccountNotificationId);

        builder.Property(notification => notification.AccountNotificationId).HasColumnName("id");
        builder.Property(notification => notification.AccountId).HasColumnName("account_id");
        builder.Property(notification => notification.NotificationType).HasColumnName("notification_type").HasConversion<EnumConverter<NotificationType>>();
        builder.Property(notification => notification.NotificationModule).HasColumnName("notification_module").HasConversion<EnumConverter<NotificationModuleType>>();
        builder.Property(notification => notification.NotificationTarget).HasColumnName("notification_target").HasConversion<EnumConverter<NotificationTargetType>>();
        builder.Property(notification => notification.Title).HasColumnName("title");
        builder.Property(notification => notification.Body).HasColumnName("body");
        builder.Property(notification => notification.ClassifiedAdData).HasColumnName("data").HasConversion<JsonConverter<ClassifiedAdObject>>();
        builder.Property(notification => notification.SocialMessageData).HasColumnName("social_data").HasConversion<JsonConverter<SocialMessageObject>>();
        builder.Property(notification => notification.ConversationMessageData).HasColumnName("message_data").HasConversion<JsonConverter<ConversationMessageObject>>();
        builder.Property(notification => notification.SentDate).HasColumnName("send_date");
        builder.Property(notification => notification.IsRead).HasColumnName("is_read");
        
        builder.Property(notification => notification.CreatedBy).HasColumnName("created_by");
        builder.Property(notification => notification.CreatedUtc).HasColumnName("created_at");
        builder.Property(notification => notification.ModifiedBy).HasColumnName("modified_by");
        builder.Property(notification => notification.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(notification => notification.DeletedBy).HasColumnName("deleted_by");
        builder.Property(notification => notification.DeletedUtc).HasColumnName("deleted_at");
    }
}