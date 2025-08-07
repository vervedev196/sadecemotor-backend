using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MotorcycleEntityTypeConfiguration : IEntityTypeConfiguration<Motorcycle>
{
    public void Configure(EntityTypeBuilder<Motorcycle> builder)
    {
        builder.ToTable("motorcycles");
        builder.HasKey(motorcycle => motorcycle.MotorcycleId);
        builder.HasIndex(motorcycle => motorcycle.BrandId);
        builder.HasIndex(motorcycle => motorcycle.BrandModelId);
        builder.HasIndex(motorcycle => new { motorcycle.DeletedBy, motorcycle.DeletedUtc }).HasDatabaseName("IX_motorcycles_soft_delete");

        builder.Property(motorcycle => motorcycle.MotorcycleId).HasColumnName("id");
        builder.Property(motorcycle => motorcycle.Name).HasColumnName("name");
        builder.Property(motorcycle => motorcycle.BrandId).HasColumnName("brand_id");
        builder.Property(motorcycle => motorcycle.BrandModelId).HasColumnName("brand_model_id");
        builder.Property(motorcycle => motorcycle.Slug).HasColumnName("slug");

        builder.Property(rating => rating.CreatedBy).HasColumnName("created_by");
        builder.Property(rating => rating.CreatedUtc).HasColumnName("created_at");
        builder.Property(rating => rating.ModifiedBy).HasColumnName("modified_by");
        builder.Property(rating => rating.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(rating => rating.DeletedBy).HasColumnName("deleted_by");
        builder.Property(rating => rating.DeletedUtc).HasColumnName("deleted_at");

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}