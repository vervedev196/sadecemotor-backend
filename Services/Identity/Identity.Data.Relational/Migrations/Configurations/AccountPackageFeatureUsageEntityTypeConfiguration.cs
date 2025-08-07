using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountPackageFeatureUsageEntityTypeConfiguration : IEntityTypeConfiguration<AccountPackageFeatureUsage>
{
    public void Configure(EntityTypeBuilder<AccountPackageFeatureUsage> builder)
    {
        builder.ToTable("account_package_feature_usages");
        builder.HasKey(p => p.AccountPackageFeatureUsageId);

        builder.Property(p => p.AccountPackageFeatureUsageId).HasColumnName("id");
        builder.Property(p => p.AccountPackageFeatureId).HasColumnName("account_package_feature_id");
        builder.Property(p => p.UsedAmount).HasColumnName("used_amount");

        builder.HasOne(p => p.AccountPackageFeature)
            .WithMany(p => p.AccountPackageFeatureUsages)
            .HasForeignKey(p => p.AccountPackageFeatureId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();

    }
}