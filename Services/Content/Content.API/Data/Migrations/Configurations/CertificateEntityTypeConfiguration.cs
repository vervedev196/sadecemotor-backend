using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class CertificateEntityTypeConfiguration : IEntityTypeConfiguration<Certificate>
{
    public void Configure(EntityTypeBuilder<Certificate> builder)
    {
        builder.ToTable("certificates");
        builder.HasKey(certificate => certificate.CertificateId);
        
        builder.Property(certificate => certificate.CertificateId).HasColumnName("id");
        builder.Property(certificate => certificate.CourseId).HasColumnName("course_id");
        builder.Property(certificate => certificate.AccountId).HasColumnName("account_id");
        builder.Property(certificate => certificate.CertificateDate).HasColumnName("certificate_date");
        builder.Property(certificate => certificate.CertificateUrl).HasColumnName("certificate_url");
        
        builder.Property(blogCategory => blogCategory.CreatedBy).HasColumnName("created_by");
        builder.Property(blogCategory => blogCategory.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogCategory => blogCategory.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogCategory => blogCategory.DeletedUtc == null);
    }
}