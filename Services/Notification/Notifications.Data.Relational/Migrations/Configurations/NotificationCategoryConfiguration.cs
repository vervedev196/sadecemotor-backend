using Notifications.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class NotificationCategoryConfiguration : IEntityTypeConfiguration<NotificationCategory>
{
    public void Configure(EntityTypeBuilder<NotificationCategory> builder)
    {
        builder.ToTable("notification_category");
        builder.HasKey(category => category.NotificationCategoryId);

        builder.Property(category => category.NotificationCategoryId).HasColumnName("id");
        builder.Property(category => category.ModuleType).HasColumnName("module_type").HasConversion<EnumConverter<NotificationModuleType>>();
        builder.Property(category => category.Name).HasColumnName("name");
        builder.Property(category => category.Order).HasColumnName("order");
    }
}