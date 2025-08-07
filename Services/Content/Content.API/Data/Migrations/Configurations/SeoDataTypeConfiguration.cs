using Content.API.Data.Constants;
using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class SeoDataTypeConfiguration : IEntityTypeConfiguration<SeoData>
{
    public void Configure(EntityTypeBuilder<SeoData> builder)
    {
        builder.ToTable("seo_datas");
        builder.HasKey(seoData => seoData.SeoDataId);

        builder.Property(seoData => seoData.SeoDataId).HasColumnName("id");
        builder.Property(seoData => seoData.SeoDataType).HasColumnName("seo_data_type").HasConversion<EnumConverter<SeoDataType>>();
        builder.Property(seoData => seoData.Title).HasColumnName("title");
        builder.Property(seoData => seoData.ShortDescription).HasColumnName("short_description");
        builder.Property(seoData => seoData.LongDescription).HasColumnName("long_description");
        builder.Property(seoData => seoData.Slug).HasColumnName("slug");

        builder.Property(blogCategory => blogCategory.CreatedBy).HasColumnName("created_by");
        builder.Property(blogCategory => blogCategory.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogCategory => blogCategory.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.DeletedBy).HasColumnName("deleted_by");
        builder.Property(blogCategory => blogCategory.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogCategory => blogCategory.DeletedUtc == null);
    }
}