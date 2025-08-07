using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MotorcycleMetadataTypeValueEntityTypeConfiguration : IEntityTypeConfiguration<MotorcycleMetadataTypeValue>
{
    public void Configure(EntityTypeBuilder<MotorcycleMetadataTypeValue> builder)
    {
        builder.ToTable("motorcycle_metadata_type_values");
        builder.HasKey(metadata => metadata.MotorcycleMetadataTypeValueId);
        builder.HasIndex(metadata => metadata.MotorcycleId);
        builder.HasIndex(metadata => metadata.MetadataTypeId);
        builder.HasIndex(metadata => metadata.MetadataValueId);

        builder.Property(metadata => metadata.MotorcycleMetadataTypeValueId).HasColumnName("id");
        builder.Property(metadata => metadata.MotorcycleId).HasColumnName("motorcycle_id");
        builder.Property(metadata => metadata.MetadataTypeId).HasColumnName("metadata_type_id");
        builder.Property(metadata => metadata.MetadataValueId).HasColumnName("metadata_value_id");
        builder.Property(metadata => metadata.ValueText).HasColumnName("metadata_value_text");
        
        builder.Property(rating => rating.CreatedBy).HasColumnName("created_by");
        builder.Property(rating => rating.CreatedUtc).HasColumnName("created_at");
        builder.Property(rating => rating.ModifiedBy).HasColumnName("modified_by");
        builder.Property(rating => rating.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(rating => rating.DeletedBy).HasColumnName("deleted_by");
        builder.Property(rating => rating.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}