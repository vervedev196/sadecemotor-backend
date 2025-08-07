using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class NewletterEntityTypeConfiguration : IEntityTypeConfiguration<Newsletter>
{
    public void Configure(EntityTypeBuilder<Newsletter> builder)
    {
        builder.ToTable("newsletter");
        builder.HasKey(lesson => lesson.NewletterId);

        builder.Property(newsletter => newsletter.NewletterId).HasColumnName("id");
        builder.Property(newsletter => newsletter.Email).HasColumnName("email");
        builder.Property(newsletter => newsletter.IsSubscribed).HasColumnName("is_subscribed");
        builder.Property(newsletter => newsletter.SubscriptionDate).HasColumnName("subscription_date");
        builder.Property(newsletter => newsletter.ModuleType).HasColumnName("module_type").HasConversion<EnumConverter<NewsletterModuleType>>();

        builder.Property(newsletter => newsletter.CreatedBy).HasColumnName("created_by");
        builder.Property(newsletter => newsletter.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(newsletter => newsletter.ModifiedBy).HasColumnName("modified_by");
        builder.Property(newsletter => newsletter.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(newsletter => newsletter.DeletedBy).HasColumnName("deleted_by");
        builder.Property(newsletter => newsletter.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(lesson => !lesson.DeletedUtc.HasValue);
    }
}