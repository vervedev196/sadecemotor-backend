using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdComplaintEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdComplaint>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdComplaint> builder)
    {
        builder.ToTable("classified_ad_complaints");
        builder.HasKey(ad => ad.ClassifiedAdComplaintId);

        builder.Property(ad => ad.ClassifiedAdComplaintId).HasColumnName("id");
        builder.Property(ad => ad.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(ad => ad.Reason).HasColumnName("reason");

        builder.Property(ad => ad.CreatedBy).HasColumnName("created_by");
        builder.Property(ad => ad.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ad => ad.ModifiedBy).HasColumnName("modified_by");
        builder.Property(ad => ad.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}