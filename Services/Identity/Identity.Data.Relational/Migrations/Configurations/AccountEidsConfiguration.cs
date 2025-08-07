using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountEidsConfiguration : IEntityTypeConfiguration<AccountEids>
{
    public void Configure(EntityTypeBuilder<AccountEids> builder)
    {
        builder.ToTable("account_eids");
        builder.HasKey(acc => acc.AccountEidsId);
        
        builder.Property(acc => acc.AccountEidsId).HasColumnName("id");
        builder.Property(acc => acc.AccountId).HasColumnName("account_id");
        builder.Property(acc => acc.EidsNumber).HasColumnName("eids_number");
        builder.Property(acc => acc.FirstName).HasColumnName("first_name");
        builder.Property(acc => acc.LastName).HasColumnName("last_name");
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at");
    }
}