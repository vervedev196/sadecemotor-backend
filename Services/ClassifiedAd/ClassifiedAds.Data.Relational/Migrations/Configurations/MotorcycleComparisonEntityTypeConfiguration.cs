using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MotorcycleComparisonEntityTypeConfiguration : IEntityTypeConfiguration<MotorcycleComparison>
{
    public void Configure(EntityTypeBuilder<MotorcycleComparison> builder)
    {
        builder.ToTable("motorcycle_comparisons");
        builder.HasKey(comparison => comparison.MotorcycleComparisonId);
        builder.HasIndex(comparison => new { comparison.MotorcycleOneId, comparison.MotorcycleTwoId}).IsUnique();

        builder.Property(comparison => comparison.MotorcycleComparisonId).HasColumnName("id");
        builder.Property(comparison => comparison.MotorcycleOneId).HasColumnName("motorcycle_one_id");
        builder.Property(comparison => comparison.MotorcycleTwoId).HasColumnName("motorcycle_two_id");
        builder.Property(comparison => comparison.MotorcycleThreeId).HasColumnName("motorcycle_three_id");
        builder.Property(comparison => comparison.MotorcycleFourId).HasColumnName("motorcycle_four_id");
        builder.Property(comparison => comparison.MotorcycleOneRateCount).HasColumnName("motorcycle_one_rate_id");
        builder.Property(comparison => comparison.MotorcycleTwoRateCount).HasColumnName("comparison_two_rate_id");
        
        builder.Property(comparison => comparison.CreatedBy).HasColumnName("created_by");
        builder.Property(comparison => comparison.CreatedUtc).HasColumnName("created_at");
        builder.Property(comparison => comparison.ModifiedBy).HasColumnName("modified_by");
        builder.Property(comparison => comparison.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(comparison => comparison.DeletedBy).HasColumnName("deleted_by");
        builder.Property(comparison => comparison.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}