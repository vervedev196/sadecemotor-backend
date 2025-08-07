using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Data.Relational.Entities;

namespace Notifications.Data.Relational.Migrations.Configurations;

public class AccountEntityTypeConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("account");
        builder.HasKey(account => account.AccountId);

        builder.Property(account => account.AccountId).HasColumnName("id");
        builder.Property(account => account.Email).HasColumnName("email");
        builder.Property(account => account.FirstName).HasColumnName("first_name");
        builder.Property(account => account.LastName).HasColumnName("last_name");
        builder.Property(account => account.PhoneNumber).HasColumnName("phone_number");
    }
}