using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class BrandEntityTypeConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("brands");
        builder.HasKey(brand => brand.BrandId);
        builder.HasIndex(brand => brand.CategoryId);
        
        builder.Property(brand => brand.BrandId).HasColumnName("id");
        builder.Property(brand => brand.CategoryId).HasColumnName("category_id");
        builder.Property(brand => brand.Name).HasColumnName("name");
        builder.Property(brand => brand.ImageUrl).HasColumnName("image_url");
        builder.Property(brand => brand.Slug).HasColumnName("slug");
        
        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();


        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}