using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class AccountEventEntityTypeConfiguration : IEntityTypeConfiguration<AccountEvent>
{
    public void Configure(EntityTypeBuilder<AccountEvent> builder)
    {
        builder.ToTable("account_events");
        builder.HasKey(accountEvent => accountEvent.AccountEventId);

        builder.Property(accountEvent => accountEvent.AccountEventId).HasColumnName("id");
        builder.Property(accountEvent => accountEvent.AccountId).HasColumnName("account_id");
        builder.Property(accountEvent => accountEvent.EventId).HasColumnName("event_id");
        builder.Property(accountEvent => accountEvent.AccountFullName).HasColumnName("full_name");
        builder.Property(accountEvent => accountEvent.UserName).HasColumnName("user_name");
        builder.Property(accountEvent => accountEvent.ProfilePictureUrl).HasColumnName("profile_picture_url");
        
        builder.Property(accountEvent => accountEvent.DeletedBy).HasColumnName("deleted_by");
        builder.Property(accountEvent => accountEvent.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(accountEvent => !accountEvent.DeletedUtc.HasValue);
    }
}