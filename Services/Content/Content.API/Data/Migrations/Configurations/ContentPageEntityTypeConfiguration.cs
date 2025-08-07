using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class ContentPageEntityTypeConfiguration : IEntityTypeConfiguration<ContentPage>
{
    public void Configure(EntityTypeBuilder<ContentPage> builder)
    {
        builder.ToTable("content_page");
        builder.HasKey(page => page.ContentPageId);

        builder.Property(page => page.ContentPageId).HasColumnName("id");
        builder.Property(page => page.PageType).HasColumnName("page_type").HasConversion<EnumConverter<ContentPageType>>();
        builder.Property(page => page.Status).HasColumnName("status").HasConversion<EnumConverter<ContentPageStatusType>>();
        builder.Property(page => page.Title).HasColumnName("title");
        builder.Property(page => page.ShortDescription).HasColumnName("short_description");
        builder.Property(page => page.LongDesription).HasColumnName("long_description");

        builder.Property(page => page.CreatedBy).HasColumnName("created_by");
        builder.Property(page => page.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(page => page.ModifiedBy).HasColumnName("modified_by");
        builder.Property(page => page.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(page => page.DeletedBy).HasColumnName("deleted_by");
        builder.Property(page => page.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(page => !page.DeletedUtc.HasValue);
    }
}