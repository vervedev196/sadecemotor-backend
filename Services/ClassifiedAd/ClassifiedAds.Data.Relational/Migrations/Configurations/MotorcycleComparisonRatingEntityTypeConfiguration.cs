using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MotorcycleComparisonRatingEntityTypeConfiguration : IEntityTypeConfiguration<MotorcycleComparisonRating>
{
    public void Configure(EntityTypeBuilder<MotorcycleComparisonRating> builder)
    {
        builder.ToTable("motorcycle_comparison_ratings");
        builder.HasKey(rating => rating.MotorcycleComparisonRatingId);
        builder.HasIndex(rating => rating.MotorcycleComparisonId);

        builder.Property(rating => rating.MotorcycleComparisonRatingId).HasColumnName("id");
        builder.Property(rating => rating.MotorcycleComparisonId).HasColumnName("motorcycle_comparison_id");
        builder.Property(rating => rating.MotorcycleId).HasColumnName("motorcycle_id");
        builder.Property(rating => rating.AccountId).HasColumnName("account_id");
        builder.Property(rating => rating.Rate).HasColumnName("rate");
        
        builder.Property(rating => rating.CreatedBy).HasColumnName("created_by");
        builder.Property(rating => rating.CreatedUtc).HasColumnName("created_at");
        builder.Property(rating => rating.ModifiedBy).HasColumnName("modified_by");
        builder.Property(rating => rating.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(rating => rating.DeletedBy).HasColumnName("deleted_by");
        builder.Property(rating => rating.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}