using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountPackageEntityTypeConfiguration : IEntityTypeConfiguration<AccountPackage>
{
    public void Configure(EntityTypeBuilder<AccountPackage> builder)
    {
        builder.ToTable("account_packages");
        builder.HasKey(p => p.AccountPackageId);

        builder.Property(p => p.AccountPackageId).HasColumnName("id");
        builder.Property(p => p.ReferenceAccountPackageId).HasColumnName("reference_account_package_id");
        builder.Property(p => p.AccountId).HasColumnName("account_id");
        builder.Property(p => p.PackageId).HasColumnName("package_id");
        builder.Property(p => p.PackagePeriod).HasColumnName("package_period_id").HasConversion<EnumConverter<PackagePeriod>>();
        builder.Property(p => p.StartDate).HasColumnName("start_date");
        builder.Property(p => p.EndDate).HasColumnName("end_date");
        builder.OwnsOne(acc => acc.Price, price =>
        {
            price.Property(money => money.Currency).HasColumnName("price_currency");
            price.Property(money => money.Amount).HasColumnName("price_amount");
        });
        builder.Property(p => p.IsSubscription).HasColumnName("is_subscription");
        builder.Property(p => p.Status).HasColumnName("status").HasConversion<EnumConverter<AccountPackageStatus>>();
        builder.Property(p => p.PaymentId).HasColumnName("payment_id");

        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(classifiedAdPost => !classifiedAdPost.DeletedUtc.HasValue);
    }
}