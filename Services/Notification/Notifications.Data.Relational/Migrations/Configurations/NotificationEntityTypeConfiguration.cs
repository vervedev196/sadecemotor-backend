using Notifications.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class NotificationEntityTypeConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notification");
        builder.HasKey(permission => permission.NotificationId);

        builder.Property(permission => permission.NotificationId).HasColumnName("id");
        builder.Property(permission => permission.NotificationCategoryId).HasColumnName("notification_category_id");
        builder.Property(permission => permission.NotificationType).HasColumnName("notification_type").HasConversion<EnumConverter<NotificationType>>();
        builder.Property(permission => permission.NotificationModuleType).HasColumnName("notification_module_type").HasConversion<EnumConverter<NotificationModuleType>>();
        builder.Property(permission => permission.Name).HasColumnName("name");
        builder.Property(permission => permission.PushText).HasColumnName("push_text");
        builder.Property(permission => permission.EmailBody).HasColumnName("email_body");
    }
}