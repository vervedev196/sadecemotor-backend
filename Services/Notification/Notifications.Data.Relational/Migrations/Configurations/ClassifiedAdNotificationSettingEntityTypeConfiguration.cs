using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class
    ClassifiedAdNotificationSettingEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdNotificationSetting>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdNotificationSetting> builder)
    {
        builder.ToTable("classified_ad_notification_settings");
        builder.HasKey(setting => setting.ClassifiedAdNotificationSettingId);

        builder.Property(setting => setting.ClassifiedAdNotificationSettingId).HasColumnName("id");
        builder.Property(setting => setting.AccountId).HasColumnName("account_id");
        builder.Property(setting => setting.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(setting => setting.EmailNotification).HasColumnName("email_notification");
        builder.Property(setting => setting.PushNotification).HasColumnName("push_notification");
        builder.Property(setting => setting.HasPriceLimit).HasColumnName("has_price_limit");
        builder.Property(setting => setting.PriceLimit).HasColumnName("price_limit");
        builder.Property(setting => setting.IsEnabled).HasColumnName("is_enabled");
    }
}