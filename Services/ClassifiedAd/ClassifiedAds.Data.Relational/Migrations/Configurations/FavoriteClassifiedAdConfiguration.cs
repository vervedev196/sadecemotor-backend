using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class FavoriteClassifiedAdConfiguration : IEntityTypeConfiguration<FavoriteClassifiedAd>
{
    public void Configure(EntityTypeBuilder<FavoriteClassifiedAd> builder)
    {
        builder.ToTable("favorite_classified_ads");
        builder.Ignore(fav => fav.DomainEvents);
        builder.HasKey(fav => fav.FavoriteClassifiedAdId);
        builder.HasIndex(fav => fav.FavoriteClassifiedAdListId);

        builder.Property(fav => fav.FavoriteClassifiedAdId).HasColumnName("id");
        builder.Property(fav => fav.FavoriteClassifiedAdListId).HasColumnName("list_id");
        builder.Property(fav => fav.ClassifiedAdId).HasColumnName("classified_ad_id");
        
        builder.Property(fav => fav.CreatedBy).HasColumnName("created_by");
        builder.Property(fav => fav.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(fav => fav.ModifiedBy).HasColumnName("modified_by");
        builder.Property(fav => fav.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}