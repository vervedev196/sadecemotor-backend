using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class AcceleratePackagePriceEntityTypeConfiguration : IEntityTypeConfiguration<AcceleratePackagePrice>
{
    public void Configure(EntityTypeBuilder<AcceleratePackagePrice> builder)
    {
        builder.ToTable("accelerate_package_prices");
        builder.HasKey(acc => acc.AcceleratePackagePriceId);

        builder.Property(acc => acc.AcceleratePackagePriceId).HasColumnName("id");
        builder.Property(acc => acc.AcceleratePackageId).HasColumnName("type_id");
        builder.Property(acc => acc.CategoryId).HasColumnName("category_id");
        builder.OwnsOne(acc => acc.MonthPrice, price =>
        {
            price.Property(money => money.Currency).HasColumnName("monthly_price_currency");
            price.Property(money => money.Amount).HasColumnName("monthly_price_amount");
        });
        builder.OwnsOne(acc => acc.WeekPrice, price =>
        {
            price.Property(money => money.Currency).HasColumnName("weekly_price_currency");
            price.Property(money => money.Amount).HasColumnName("weekly_price_amount");
        });

        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}