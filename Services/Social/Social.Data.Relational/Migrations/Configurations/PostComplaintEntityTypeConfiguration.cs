using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class PostComplaintEntityTypeConfiguration : IEntityTypeConfiguration<PostComplain>
{
    public void Configure(EntityTypeBuilder<PostComplain> builder)
    {
        builder.ToTable("post_complaints");
        builder.Ignore(complaint => complaint.DomainEvents);
        builder.HasKey(complaint => complaint.PostComplainId);
        
        builder.Property(complaint => complaint.PostComplainId).HasColumnName("id");
        builder.Property(complaint => complaint.PostId).HasColumnName("post_id");
        builder.Property(complaint => complaint.AccountId).HasColumnName("account_id");
        builder.Property(complaint => complaint.Reason).HasColumnName("reason");
        builder.Property(complaint => complaint.Status).HasColumnName("status").HasConversion<EnumConverter<ComplainStatusType>>();
        
        builder.Property(complaint => complaint.CreatedBy).HasColumnName("created_by");
        builder.Property(complaint => complaint.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(complaint => complaint.ModifiedBy).HasColumnName("modified_by");
        builder.Property(complaint => complaint.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(complaint => complaint.DeletedBy).HasColumnName("deleted_by");
        builder.Property(complaint => complaint.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(complaint => !complaint.DeletedUtc.HasValue);
    }
}