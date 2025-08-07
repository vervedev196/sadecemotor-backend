using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class AgreementVersionEntityTypeConfiguration : IEntityTypeConfiguration<AgreementVersion>
{
    public void Configure(EntityTypeBuilder<AgreementVersion> builder)
    {
        builder.ToTable("agreement_versions");
        builder.HasKey(blogCategory => blogCategory.AgreementVersionId);

        builder.Property(blogCategory => blogCategory.AgreementVersionId).HasColumnName("id");
        builder.Property(blogCategory => blogCategory.AgreementId).HasColumnName("agreement_id");
        builder.Property(blogCategory => blogCategory.Content).HasConversion<string>().HasColumnName("content");
        builder.Property(blogCategory => blogCategory.VersionNumber).HasColumnName("version_number");
        builder.Property(blogCategory => blogCategory.Status).HasColumnName("status").HasConversion<EnumConverter<AgreementStatusType>>();
        builder.Property(blogCategory => blogCategory.StartDate).HasColumnName("start_date").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.EndDate).HasColumnName("end_date").HasConversion<DateTimeConverter>();

        builder.Property(blogCategory => blogCategory.CreatedBy).HasColumnName("created_by");
        builder.Property(blogCategory => blogCategory.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogCategory => blogCategory.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogCategory => blogCategory.DeletedUtc == null);
    }
}