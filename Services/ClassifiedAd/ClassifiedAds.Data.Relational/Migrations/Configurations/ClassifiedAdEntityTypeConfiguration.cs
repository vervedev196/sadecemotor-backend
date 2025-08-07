using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAd>
{
    public void Configure(EntityTypeBuilder<ClassifiedAd> builder)
    {
        builder.ToTable("classified_ads");
        builder.HasKey(ad => ad.ClassifiedAdId);
        builder.HasIndex(ad => ad.ClassifiedAdNumber);
        builder.HasIndex(ad => ad.BrandId);
        builder.HasIndex(ad => ad.BrandModelId);
        builder.HasIndex(ad => ad.CustomerId);

        builder.Property(ad => ad.ClassifiedAdId).HasColumnName("id");
        builder.Property(ad => ad.BrandId).HasColumnName("brand_id");
        builder.Property(ad => ad.BrandModelId).HasColumnName("brand_model_id");
        builder.Property(ad => ad.CustomerId).HasColumnName("customer_id");
        builder.Property(ad => ad.CategoryId).HasColumnName("category_id");
        builder.Property(ad => ad.CityId).HasColumnName("city_id");
        builder.Property(ad => ad.TownId).HasColumnName("town_id");

        builder.Property(ad => ad.ClassifiedAdNumber).HasColumnName("classified_ad_number").HasDefaultValueSql("nextval('\"ClassifiedAdNumbers\"')");
        builder.Property(ad => ad.ImpressionCount).HasColumnName("impression_count").HasDefaultValue(0);
        builder.Property(ad => ad.ExploreViewCount).HasColumnName("explore_count").HasDefaultValue(0);
        builder.Property(ad => ad.Slug).HasColumnName("slug");
        builder.Property(ad => ad.Title).HasColumnName("title");
        builder.Property(ad => ad.Description).HasColumnName("description");
        builder.OwnsOne(ad => ad.Price, price =>
        {
            price.Property(money => money.Currency).HasColumnName("currency");
            price.Property(money => money.Amount).HasColumnName("amount");
        });
        builder.Property(ad => ad.CommunicationPreference).HasColumnName("communication_preference")
            .HasConversion<EnumConverter<CommunicationPreferenceType>>();
        builder.Property(ad => ad.Status).HasColumnName("status").HasConversion<EnumConverter<ClassifiedAdStatusType>>();
        builder.Property(ad => ad.ClassifiedAdPriceHistories).HasColumnName("price_history").HasColumnType("jsonb")
            .HasConversion<JsonConverter<List<ClassifiedAdPriceHistory>>>();

        builder.Property(ad => ad.ApprovedBy).HasColumnName("approved_by");
        builder.Property(ad => ad.ApprovedAt).HasColumnName("approved_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.PublicationEndDate).HasColumnName("publication_end_date").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.UnPublishDate).HasColumnName("unpublish_date").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.Reason).HasColumnName("reason");
        
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.Property(ad => ad.Device).HasColumnName("device");

        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}