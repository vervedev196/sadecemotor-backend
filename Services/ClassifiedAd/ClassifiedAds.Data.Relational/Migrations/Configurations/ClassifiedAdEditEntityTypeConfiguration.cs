using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdEditEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdEdit>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdEdit> builder)
    {
        builder.ToTable("classified_ad_edits");
        builder.HasKey(ad => ad.ClassifiedAdEditId);
        builder.HasIndex(ad => ad.ChangeStatusType);
        builder.HasIndex(ad => new { ad.ClassifiedAdId, ad.ChangeStatusType });
        builder.HasIndex(ad => ad.DeletedUtc).HasFilter("deleted_at IS NULL");

        builder.Property(ad => ad.ClassifiedAdEditId).HasColumnName("id");
        builder.Property(ad => ad.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(ad => ad.Data).HasColumnName("data").HasColumnType("jsonb").HasConversion<JsonConverter<ClassifiedAdEditData>>();
        builder.Property(ad => ad.MediaData).HasColumnName("media_data").HasColumnType("jsonb").HasConversion<JsonConverter<ClassifiedAdEditImageData>>();
        builder.Property(ad => ad.ChangeStatusType).HasColumnName("status_type").HasConversion<EnumConverter<ClassifiedAdChangeStatusType>>();
        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.DeletedBy).HasColumnName("deleted_by");
        builder.Property(ad => ad.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ApprovedBy).HasColumnName("approved_by");
        builder.Property(ad => ad.ApprovedUtc).HasColumnName("approved_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.RejectedBy).HasColumnName("rejected_by");
        builder.Property(ad => ad.RejectedReason).HasColumnName("rejected_reason");
        builder.Property(ad => ad.RejectedUtc).HasColumnName("rejected_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}