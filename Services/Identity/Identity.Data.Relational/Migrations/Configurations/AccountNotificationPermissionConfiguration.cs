using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountNotificationPermissionConfiguration : IEntityTypeConfiguration<AccountNotificationPermission>
{
    public void Configure(EntityTypeBuilder<AccountNotificationPermission> builder)
    {
        builder.ToTable("account_notification_permission");
        builder.HasKey(permission => permission.AccountNotificationPermissionId);

        builder.Property(permission => permission.AccountNotificationPermissionId).HasColumnName("id");
        builder.Property(permission => permission.NotificationPermissionId).HasColumnName("notification_permission_id");
        builder.Property(permission => permission.AccountId).HasColumnName("account_id");
        builder.Property(permission => permission.Email).HasColumnName("email");
        builder.Property(permission => permission.Mobile).HasColumnName("mobile");
    }
}