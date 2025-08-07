using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class CommunicationPermissionConfiguration : IEntityTypeConfiguration<CommunicationPermission>
{
    public void Configure(EntityTypeBuilder<CommunicationPermission> builder)
    {
        builder.ToTable("communication_permission");
        builder.HasKey(cp => cp.CommunicationPermissionId);

        builder.Property(cp => cp.CommunicationPermissionId).HasColumnName("id");
        builder.Property(cp => cp.Email).HasColumnName("email");
        builder.Property(cp => cp.EmailConsented).HasColumnName("email_consented");
        builder.Property(cp => cp.EmailTransactionId).HasColumnName("email_transaction_id");
        builder.Property(cp => cp.PhoneNumber).HasColumnName("phone_number");
        builder.Property(cp => cp.PhoneNumberTransactionId).HasColumnName("phone_number_transaction_id");
        builder.Property(cp => cp.PhoneNumberConsented).HasColumnName("phone_number_consented");
        builder.Property(cp => cp.SourceId).HasColumnName("source_id");
        builder.Property(cp => cp.Source).HasColumnName("source").HasConversion<EnumConverter<CommunicationPermissionSourceType>>();
        builder.Property(cp => cp.IsSent).HasColumnName("is_sent");
        builder.Property(cp => cp.LastCheckedAt).HasColumnName("last_checked_at").HasConversion<DateTimeConverter>();

        builder.Property(fav => fav.CreatedBy).HasColumnName("created_by");
        builder.Property(fav => fav.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(fav => fav.ModifiedBy).HasColumnName("modified_by");
        builder.Property(fav => fav.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        
        builder.Property(acc => acc.AccountType).HasColumnName("account_type").HasConversion<EnumConverter<AccountType>>();
        
        builder.HasQueryFilter(acc => !acc.DeletedUtc.HasValue);
    }
}