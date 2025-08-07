using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class BrandPoolEntityTypeConfiguration : IEntityTypeConfiguration<BrandPool>
{
    public void Configure(EntityTypeBuilder<BrandPool> builder)
    {
        builder.ToTable("brand_pools");
        builder.HasKey(brandPool => brandPool.BrandPoolId);
        
        builder.Property(brandPool => brandPool.BrandPoolId).HasColumnName("id");
        builder.Property(brandPool => brandPool.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(brandPool => brandPool.Name).HasColumnName("name");
        builder.Property(brandPool => brandPool.ApprovedBy).HasColumnName("approved_by");
        builder.Property(brandPool => brandPool.ApprovedUtc).HasColumnName("approved_at").HasConversion<DateTimeConverter>();
    }
}