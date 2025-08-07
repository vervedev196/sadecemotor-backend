using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class CommunityNotificationSettingEntityType : IEntityTypeConfiguration<CommunityNotificationSetting>
{
    public void Configure(EntityTypeBuilder<CommunityNotificationSetting> builder)
    {
        builder.ToTable("community_notification_setting");
        builder.HasKey(setting => setting.CommunityNotificationSettingId);

        builder.Property(setting => setting.CommunityNotificationSettingId).HasColumnName("id");
        builder.Property(setting => setting.AccountId).HasColumnName("account_id");
        builder.Property(setting => setting.CommunityId).HasColumnName("community_id");
        builder.Property(setting => setting.EmailNotification).HasColumnName("email_notification");
        builder.Property(setting => setting.PushNotification).HasColumnName("push_notification");
        builder.Property(setting => setting.NotificationType).HasColumnName("notification_type").HasConversion<EnumConverter<CommunityNotificationType>>();
    }
}