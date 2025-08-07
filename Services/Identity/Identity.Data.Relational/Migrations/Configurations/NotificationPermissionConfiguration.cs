using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class NotificationPermissionConfiguration : IEntityTypeConfiguration<NotificationPermission>
{
    public void Configure(EntityTypeBuilder<NotificationPermission> builder)
    {
        builder.ToTable("notification_permission");
        builder.HasKey(permission => permission.NotificationPermissionId);

        builder.Property(permission => permission.NotificationPermissionId).HasColumnName("id");
        builder.Property(permission => permission.NotificationCategoryId).HasColumnName("notification_category_id");
        builder.Property(permission => permission.Name).HasColumnName("name");
    }
}