using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountPackageFeatureEntityTypeConfiguration : IEntityTypeConfiguration<AccountPackageFeature>
{
    public void Configure(EntityTypeBuilder<AccountPackageFeature> builder)
    {
        builder.ToTable("account_package_features");
        builder.HasKey(p => p.AccountPackageFeatureId);

        builder.Property(p => p.AccountPackageFeatureId).HasColumnName("id");
        builder.Property(p => p.AccountPackageId).HasColumnName("account_package_id");
        builder.Property(p => p.Name).HasColumnName("name");
        builder.Property(p => p.PackageFeatureType).HasColumnName("package_feature_type").HasConversion<EnumConverter<PackageFeatureType>>();
        builder.Property(p => p.PackageFeatureTypeKey).HasColumnName("package_feature_type_key");
        builder.Property(p => p.PackageFeatureTypeQuota).HasColumnName("package_feature_type_quota");

        builder.HasOne(p => p.AccountPackage)
            .WithMany(p => p.AccountPackageFeatures)
            .HasForeignKey(p => p.AccountPackageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.AccountPackageFeatureUsages)
            .WithOne(p => p.AccountPackageFeature)
            .HasForeignKey(p => p.AccountPackageFeatureId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}