using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountCommunicationPermissionConfiguration : IEntityTypeConfiguration<AccountCommunicationPermission>
{
    public void Configure(EntityTypeBuilder<AccountCommunicationPermission> builder)
    {
        builder.ToTable("account_communication_permissions");
        builder.HasKey(acc => acc.AccountCommunicationPermissionId);
        
        builder.Property(acc => acc.AccountCommunicationPermissionId).HasColumnName("id");
        builder.Property(acc => acc.AccountId).HasColumnName("account_id");
        builder.Property(acc => acc.Email).HasColumnName("email");
        builder.Property(acc => acc.EmailConsented).HasColumnName("email_consented");
        builder.Property(acc => acc.Phone).HasColumnName("phone");
        builder.Property(acc => acc.PhoneConsented).HasColumnName("phone_consented");
        builder.Property(acc => acc.EmailTransactionId).HasColumnName("email_transaction_id");
        builder.Property(acc => acc.PhoneTransactionId).HasColumnName("phone_transaction_id");
        builder.Property(acc => acc.Completed).HasColumnName("completed");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.LastCheckedUtc).HasColumnName("last_checked_at").HasConversion<DateTimeConverter>();
    }
}