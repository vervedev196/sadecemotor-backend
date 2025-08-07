using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class NotificationCategoryConfiguration : IEntityTypeConfiguration<NotificationCategory>
{
    public void Configure(EntityTypeBuilder<NotificationCategory> builder)
    {
        builder.ToTable("notification_category");
        builder.HasKey(category => category.NotificationCategoryId);

        builder.Property(category => category.NotificationCategoryId).HasColumnName("id");
        builder.Property(category => category.Name).HasColumnName("name");
    }
}