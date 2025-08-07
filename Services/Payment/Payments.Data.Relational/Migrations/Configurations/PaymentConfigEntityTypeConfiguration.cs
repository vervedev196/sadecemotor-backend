using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Payments.Data.Relational.Migrations.Configurations;

public class PaymentConfigEntityTypeConfiguration : IEntityTypeConfiguration<PaymentConfig>
{
    public void Configure(EntityTypeBuilder<PaymentConfig> builder)
    {
        builder.ToTable("payment_configs");
        builder.Ignore(paymentConfig => paymentConfig.DomainEvents);
        builder.HasKey(paymentConfig => paymentConfig.PaymentConfigId);

        builder.Property(paymentConfig => paymentConfig.PaymentConfigId).HasColumnName("id");
        builder.Property(paymentConfig => paymentConfig.PaymentConfigType).HasColumnName("type").HasConversion<EnumConverter<PaymentConfigType>>();
        builder.Property(paymentConfig => paymentConfig.Value).HasColumnName("value");
        builder.Property(paymentConfig => paymentConfig.CreatedBy).HasColumnName("created_by");
        builder.Property(paymentConfig => paymentConfig.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(paymentConfig => paymentConfig.ModifiedBy).HasColumnName("modified_by");
        builder.Property(paymentConfig => paymentConfig.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(paymentConfig => paymentConfig.DeletedBy).HasColumnName("deleted_by");
        builder.Property(paymentConfig => paymentConfig.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
    }
}