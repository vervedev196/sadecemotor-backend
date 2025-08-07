using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataValueEntityTypeConfiguration : IEntityTypeConfiguration<MetadataValue>
{
    public void Configure(EntityTypeBuilder<MetadataValue> builder)
    {
        builder.ToTable("metadata_values");
        builder.HasKey(metadataValue => metadataValue.MetadataValueId);
        builder.HasIndex(metadataValue => metadataValue.MetadataTypeId);

        builder.Property(metadataValue => metadataValue.MetadataValueId).HasColumnName("id");
        builder.Property(metadataValue => metadataValue.MetadataTypeId).HasColumnName("metadata_type_id");
        builder.Property(metadataValue => metadataValue.Value).HasColumnName("value");
        builder.Property(metadataValue => metadataValue.Order).HasColumnName("order");
        
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}