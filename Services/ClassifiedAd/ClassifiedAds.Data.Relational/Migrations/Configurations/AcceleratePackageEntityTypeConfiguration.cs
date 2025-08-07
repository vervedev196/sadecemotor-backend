using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class AcceleratePackageEntityTypeConfiguration : IEntityTypeConfiguration<AcceleratePackage>
{
    public void Configure(EntityTypeBuilder<AcceleratePackage> builder)
    {
        builder.ToTable("accelerate_packages");
        builder.HasKey(x => x.AcceleratePackageId);

        builder.Property(x => x.AcceleratePackageId).HasColumnName("id");
        builder.Property(x => x.Name).HasColumnName("name");
        builder.Property(x => x.Description).HasColumnName("description");
        builder.Property(x => x.IsPopular).HasColumnName("is_popular");
        builder.Property(x => x.Features).HasColumnName("features").HasColumnType("jsonb")
            .HasConversion<JsonConverter<List<string>>>();
        builder.Property(x => x.AcceleratePlace).HasColumnName("accelerate_place")
            .HasConversion<EnumConverter<AcceleratePlace>>();
        builder.Property(x => x.Order).HasColumnName("order");
        
        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}