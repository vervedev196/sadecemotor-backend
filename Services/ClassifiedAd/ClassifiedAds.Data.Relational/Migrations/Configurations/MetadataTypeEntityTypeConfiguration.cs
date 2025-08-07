using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataTypeEntityTypeConfiguration : IEntityTypeConfiguration<MetadataType>
{
    public void Configure(EntityTypeBuilder<MetadataType> builder)
    {
        builder.ToTable("metadata_types");
        builder.HasKey(metadataType => metadataType.MetadataTypeId);
        builder.HasIndex(metadataType => metadataType.CategoryId);
        builder.HasIndex(metadataType => metadataType.MetadataTypeGroupId);

        builder.Property(metadataType => metadataType.MetadataTypeId).HasColumnName("id");
        builder.Property(metadataType => metadataType.CategoryId).HasColumnName("category_id");
        builder.Property(metadataType => metadataType.MetadataTypeGroupId).HasColumnName("group_id");
        builder.Property(metadataType => metadataType.Name).HasColumnName("name");
        builder.Property(metadataType => metadataType.Suffix).HasColumnName("suffix");
        
        builder.Property(metadataType => metadataType.CreatedBy).HasColumnName("created_by");
        builder.Property(metadataType => metadataType.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(metadataType => metadataType.ModifiedBy).HasColumnName("modified_by");
        builder.Property(metadataType => metadataType.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(metadataType => metadataType.DeletedBy).HasColumnName("deleted_by");
        builder.Property(metadataType => metadataType.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}