using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdAcceleratePackageEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdAcceleratePackage>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdAcceleratePackage> builder)
    {
        builder.ToTable("classified_ad_accelerate_packages");
        builder.HasKey(x => x.ClassifiedAdAcceleratePackageId);
        
        builder.Property(x => x.ClassifiedAdAcceleratePackageId).HasColumnName("id");
        builder.Property(x => x.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(x => x.AcceleratePackagePriceId).HasColumnName("accelerate_package_price_id");
        builder.Property(x => x.PaymentId).HasColumnName("payment_id");
        builder.OwnsOne(acc => acc.Price, price =>
        {
            price.Property(money => money.Currency).HasColumnName("price_currency");
            price.Property(money => money.Amount).HasColumnName("price_amount");
        });
        builder.Property(x => x.AcceleratePlace).HasColumnName("accelerate_place").HasConversion<EnumConverter<AcceleratePlace>>();
        builder.Property(x => x.StartDate).HasColumnName("start_date").HasConversion<DateTimeConverter>();
        builder.Property(x => x.EndDate).HasColumnName("end_date").HasConversion<DateTimeConverter>();
        builder.Property(x => x.Period).HasColumnName("period").HasConversion<EnumConverter<ClassifiedAdAcceleratePackagePeriod>>();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<EnumConverter<ClassifiedAdAcceleratePackageStatus>>();

        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);

    }
}