using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataEntityTypeConfiguration : IEntityTypeConfiguration<Metadata>
{
    public void Configure(EntityTypeBuilder<Metadata> builder)
    {
        builder.ToTable("metadata");
        builder.HasKey(metadata => metadata.MetadataId);
        builder.HasIndex(metadata => metadata.ClassifiedAdId);
        
        builder.Property(metadata => metadata.MetadataId).HasColumnName("id");
        builder.Property(metadata => metadata.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(metadata => metadata.MetadataTypeId).HasColumnName("type_id");
        builder.Property(metadata => metadata.MetadataValueId).HasColumnName("value_id");
        builder.Property(metadata => metadata.MetadataFormType).HasColumnName("form_type").HasConversion<EnumConverter<MetadataFormType>>();
        
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(metadata => !metadata.DeletedUtc.HasValue);
    }
}