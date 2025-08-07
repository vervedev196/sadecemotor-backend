using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataTypeGroupEntityTypeConfiguration : IEntityTypeConfiguration<MetadataTypeGroup>
{
    public void Configure(EntityTypeBuilder<MetadataTypeGroup> builder)
    {
        builder.ToTable("metadata_type_group");
        builder.HasKey(metadata => metadata.MetadataTypeGroupId);

        builder.Property(metadata => metadata.MetadataTypeGroupId).HasColumnName("id");
        builder.Property(metadata => metadata.Name).HasColumnName("name");
        builder.Property(metadata => metadata.Order).HasColumnName("order");
        
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at");
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
        
    }
}