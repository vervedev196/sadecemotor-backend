using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class PackageEntityTypeConfiguration : IEntityTypeConfiguration<Package>
{
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.ToTable("packages");
        builder.HasKey(p => p.PackageId);

        builder.Property(p => p.PackageId).HasColumnName("id");
        builder.Property(p => p.PackageType).HasColumnName("package_type").HasConversion<EnumConverter<PackageType>>();
        builder.Property(p => p.Name).HasColumnName("name");
        builder.Property(p => p.PackagePeriodPrices).HasColumnName("package_period_prices")
            .HasColumnType("jsonb").HasConversion<JsonConverter<List<PackagePeriodPrice>>>();
        builder.Property(p => p.FeatureDescriptions).HasColumnName("feature_descriptions").HasColumnType("jsonb")
            .HasConversion<JsonConverter<List<string>>>();
        builder.Property(p => p.IsVisible).HasColumnName("is_visible");
        builder.Property(p => p.IsDefaultForAll).HasColumnName("is_default_fol_all");
        builder.Property(p => p.Order).HasColumnName("order");
        builder.Property(p => p.IsSubscription).HasColumnName("is_subscription");
        
        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(classifiedAdPost => !classifiedAdPost.DeletedUtc.HasValue);
    }
}

public class PackageFeatureEntityTypeConfiguration : IEntityTypeConfiguration<PackageFeature>
{
    public void Configure(EntityTypeBuilder<PackageFeature> builder)
    {
        builder.ToTable("package_features");
        builder.HasKey(p => p.PackageFeatureId);

        builder.Property(p => p.PackageFeatureId).HasColumnName("id");
        builder.Property(p => p.Name).HasColumnName("name");
        builder.Property(p => p.IsMainFeature).HasColumnName("is_main_feature");
        builder.Property(p => p.PackageFeatureType).HasColumnName("package_feature_type").HasConversion<EnumConverter<PackageFeatureType>>();
        builder.Property(p => p.PackageFeatureTypeKey).HasColumnName("package_feature_type_key");
        builder.Property(p => p.PackageFeatureTypeQuota).HasColumnName("package_feature_type_quota");
        
        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(classifiedAdPost => !classifiedAdPost.DeletedUtc.HasValue);
    }
}