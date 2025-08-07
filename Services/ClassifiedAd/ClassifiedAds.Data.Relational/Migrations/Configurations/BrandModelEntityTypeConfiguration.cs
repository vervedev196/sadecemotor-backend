using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class BrandModelEntityTypeConfiguration : IEntityTypeConfiguration<BrandModel>
{
    public void Configure(EntityTypeBuilder<BrandModel> builder)
    {
        builder.ToTable("brand_models");
        builder.HasKey(model => model.BrandModelId);
        builder.HasIndex(model => model.BrandId);
        
        builder.Property(model => model.BrandModelId).HasColumnName("id");
        builder.Property(model => model.BrandId).HasColumnName("brand_id");
        builder.Property(model => model.VehicleTypeId).HasColumnName("vehicle_type_id");
        builder.Property(model => model.Name).HasColumnName("name");
        builder.Property(model => model.ImageUrl).HasColumnName("image_url");
        builder.Property(model => model.Slug).HasColumnName("slug");

        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(brandModel => brandModel.DeletedBy).HasColumnName("deleted_by");
        builder.Property(brandModel => brandModel.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}