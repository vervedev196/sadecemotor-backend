using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MotorcycleEditorReviewEntityTypeConfiguration : IEntityTypeConfiguration<MotorcycleEditorReview>
{
    public void Configure(EntityTypeBuilder<MotorcycleEditorReview> builder)
    {
        builder.ToTable("motorcycle_editor_reviews");
        builder.HasKey(review => review.MotorcycleEditorReviewId);
        builder.HasIndex(review => review.MotorcycleId);

        builder.Property(review => review.MotorcycleEditorReviewId).HasColumnName("id");
        builder.Property(review => review.MotorcycleId).HasColumnName("motorcycle_id");
        builder.Property(review => review.EditorFullname).HasColumnName("editor_fullname");
        builder.Property(review => review.ReviewText).HasColumnName("review_text");
        builder.Property(review => review.Rate).HasColumnName("rate");
        
        builder.Property(rating => rating.CreatedBy).HasColumnName("created_by");
        builder.Property(rating => rating.CreatedUtc).HasColumnName("created_at");
        builder.Property(rating => rating.ModifiedBy).HasColumnName("modified_by");
        builder.Property(rating => rating.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(rating => rating.DeletedBy).HasColumnName("deleted_by");
        builder.Property(rating => rating.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}