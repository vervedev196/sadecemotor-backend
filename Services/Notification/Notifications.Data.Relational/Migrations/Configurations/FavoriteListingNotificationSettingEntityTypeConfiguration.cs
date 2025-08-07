using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class FavoriteListingNotificationSettingEntityTypeConfiguration : IEntityTypeConfiguration<FavoriteListNotificationSetting>
{
    public void Configure(EntityTypeBuilder<FavoriteListNotificationSetting> builder)
    {
        builder.ToTable("favorite_listing_notification_settings");
        builder.HasKey(setting => setting.FavoriteListingNotificationSettingId);

        builder.Property(setting => setting.FavoriteListingNotificationSettingId).HasColumnName("id");
        builder.Property(setting => setting.AccountId).HasColumnName("account_id");
        builder.Property(setting => setting.FavoriteListId).HasColumnName("favorite_list_id");
        builder.Property(setting => setting.EmailNotification).HasColumnName("email_notification");
        builder.Property(setting => setting.PushNotification).HasColumnName("push_notification");
        
        builder.Property(notification => notification.CreatedBy).HasColumnName("created_by");
        builder.Property(notification => notification.CreatedUtc).HasColumnName("created_at");
        builder.Property(notification => notification.ModifiedBy).HasColumnName("modified_by");
        builder.Property(notification => notification.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(notification => notification.DeletedBy).HasColumnName("deleted_by");
        builder.Property(notification => notification.DeletedUtc).HasColumnName("deleted_at");
    }
}