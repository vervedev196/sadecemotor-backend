using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Migrations.Configurations;

public class PaymentEntityTypeConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");
        builder.Ignore(payment => payment.DomainEvents);
        builder.HasKey(payment => payment.PaymentId);

        builder.Property(payment => payment.PaymentId).HasColumnName("id");
        builder.Property(payment => payment.CustomerId).HasColumnName("customer_id");
        builder.Property(payment => payment.TransactionId).HasColumnName("transaction_id");
        builder.Property(payment => payment.CartId).HasColumnName("cart_id");
        builder.Property(payment => payment.TransactionType).HasColumnName("transaction_type").HasConversion<EnumConverter<TransactionType>>();
        builder.Property(payment => payment.CardHolderName).HasColumnName("card_holder_name");
        builder.Property(payment => payment.CardNumber).HasColumnName("card_number");
        builder.Property(payment => payment.ExpMonth).HasColumnName("exp_month");
        builder.Property(payment => payment.ExpYear).HasColumnName("exp_year");
        builder.Property(payment => payment.Amount).HasColumnName("amount");
        builder.Property(payment => payment.Currency).HasColumnName("currency");
        builder.Property(payment => payment.ReturnUrl).HasColumnName("return_url");
        builder.Property(payment => payment.Response).HasColumnName("response");
        builder.Property(payment => payment.Completed).HasColumnName("completed");
        builder.Property(payment => payment.HashValue).HasColumnName("hash_value");
        builder.Property(payment => payment.ReceiptId).HasColumnName("receipt_id");
        builder.Property(payment => payment.ResultCode).HasColumnName("result_code");
        builder.Property(payment => payment.ResultDescription).HasColumnName("result_description");
        builder.Property(payment => payment.InvoiceNumber).HasColumnName("invoice_number");
        builder.Property(payment => payment.InvoiceId).HasColumnName("invoice_id");
        builder.Property(payment => payment.InvoiceXml).HasColumnName("invoice_xml");
        
        builder.Property(payment => payment.CreatedBy).HasColumnName("created_by");
        builder.Property(payment => payment.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(payment => payment.ModifiedBy).HasColumnName("modified_by");
        builder.Property(payment => payment.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
    }
}