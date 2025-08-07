using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdMediaEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdMedia>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdMedia> builder)
    {
        builder.ToTable("classified_ad_medias");
        builder.HasKey(ad => ad.ClassifiedAdMediaId);
        builder.HasIndex(ad => new { ad.ClassifiedAdId, ad.DeletedUtc}).HasFilter("deleted_at IS NULL");

        builder.Property(ad => ad.ClassifiedAdMediaId).HasColumnName("id");
        builder.Property(ad => ad.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(ad => ad.Url).HasColumnName("url");
        builder.Property(ad => ad.OriginalUrl).HasColumnName("original_url");
        builder.Property(ad => ad.MediaType).HasColumnName("type").HasConversion<EnumConverter<ClassifiedAdMediaType>>();
        
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}