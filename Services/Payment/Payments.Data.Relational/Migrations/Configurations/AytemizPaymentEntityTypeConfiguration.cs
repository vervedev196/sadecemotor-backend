using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using Payments.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Payments.Data.Relational.Migrations.Configurations;

public class AytemizPaymentEntityTypeConfiguration : IEntityTypeConfiguration<AytemizPayment>
{
    public void Configure(EntityTypeBuilder<AytemizPayment> builder)
    {
        builder.ToTable("aytemiz_payments");
        builder.HasKey(ap => ap.AytemizPaymentId);
        
        builder.Ignore(ap => ap.DomainEvents);

        builder.Property(ap => ap.AytemizPaymentId).HasColumnName("id");
        builder.Property(ap => ap.AccountId).HasColumnName("account_id");
        builder.Property(ap => ap.AytemizId).HasColumnName("aytemiz_id");
        builder.Property(ap => ap.PlateNumber).HasColumnName("plate_number");
        builder.Property(ap => ap.MobilePaymentCode).HasColumnName("mobile_payment_code");
        builder.Property(ap => ap.Completed).HasColumnName("completed");
        builder.Property(ap => ap.CompletedAt).HasColumnName("completed_at").HasConversion<DateTimeConverter>();

        builder.Property(ap => ap.LastStep).HasColumnName("last_step");
        builder.Property(ap => ap.Success).HasColumnName("success");
        builder.Property(ap => ap.ErrorMessage).HasColumnName("error_message");
        builder.Property(ap => ap.SessionToken).HasColumnName("session_token");
        builder.Property(ap => ap.PreAuthRequest).HasColumnName("preauth_request");
        builder.Property(ap => ap.PreAuthResponse).HasColumnName("preauth_response");
        builder.Property(ap => ap.CallBackRequest).HasColumnName("callback_request");
        builder.Property(ap => ap.ExpireDate).HasColumnName("expire_date").HasConversion<DateTimeConverter>();

        
        builder.Property(ap => ap.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(ap => ap.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.Property(ap => ap.AytemizTxId).ValueGeneratedOnAdd().HasColumnName("aytemiz_tx");
        builder.Property(ap => ap.Amount).HasColumnName("amount");
    }
}