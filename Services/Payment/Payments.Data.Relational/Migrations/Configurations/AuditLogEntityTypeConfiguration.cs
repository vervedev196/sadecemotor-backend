using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Payments.Data.Relational.Migrations.Configurations;

public class AuditLogEntityTypeConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("audit_logs");
        builder.HasKey(auditLog => auditLog.AuditLogId);

        builder.Property(auditLog => auditLog.AuditLogId).HasColumnName("id");
        builder.Property(auditLog => auditLog.PaymentId).HasColumnName("payment_id");
        builder.Property(auditLog => auditLog.Type).HasColumnName("type").HasConversion<EnumConverter<AuditLogType>>();
        builder.Property(auditLog => auditLog.Request).HasColumnName("request");
        builder.Property(auditLog => auditLog.Response).HasColumnName("response");
        builder.Property(auditLog => auditLog.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(auditLog => auditLog.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
    }
}