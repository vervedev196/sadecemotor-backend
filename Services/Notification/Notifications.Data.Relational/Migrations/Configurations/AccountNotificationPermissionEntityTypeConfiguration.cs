using Notifications.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class AccountNotificationPermissionEntityTypeConfiguration : IEntityTypeConfiguration<AccountNotificationPermission>
{
    public void Configure(EntityTypeBuilder<AccountNotificationPermission> builder)
    {
        builder.ToTable("account_notification_permission");
        builder.HasKey(permission => permission.AccountNotificationPermissionId);

        builder.Property(permission => permission.AccountNotificationPermissionId).HasColumnName("id");
        builder.Property(permission => permission.AccountId).HasColumnName("account_id");
        builder.Property(permission => permission.NotificationId).HasColumnName("notification_id");
        builder.Property(permission => permission.Email).HasColumnName("email");
        builder.Property(permission => permission.Mobile).HasColumnName("mobile");
        
        builder.Property(notification => notification.CreatedBy).HasColumnName("created_by");
        builder.Property(notification => notification.CreatedUtc).HasColumnName("created_at");
        builder.Property(notification => notification.ModifiedBy).HasColumnName("modified_by");
        builder.Property(notification => notification.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(notification => notification.DeletedBy).HasColumnName("deleted_by");
        builder.Property(notification => notification.DeletedUtc).HasColumnName("deleted_at");
    }
}