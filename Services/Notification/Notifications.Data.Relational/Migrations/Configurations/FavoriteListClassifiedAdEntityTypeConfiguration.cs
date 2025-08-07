using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class FavoriteListClassifiedAdEntityTypeConfiguration : IEntityTypeConfiguration<FavoriteListClassifiedAd>
{
    public void Configure(EntityTypeBuilder<FavoriteListClassifiedAd> builder)
    {
        builder.ToTable("favorite_list_classified_ads");
        builder.HasKey(setting => setting.FavoriteListClassifiedAdId);

        builder.Property(setting => setting.FavoriteListClassifiedAdId).HasColumnName("id");
        builder.Property(setting => setting.FavoriteListId).HasColumnName("favorite_list_id");
        builder.Property(setting => setting.ClassifiedAdId).HasColumnName("classified_ad_id");
    }
}