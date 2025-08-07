using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountLoginConfiguration : IEntityTypeConfiguration<IdentityUserLogin<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder)
    {
        builder.ToTable("account_logins");

        builder.Property(user => user.LoginProvider).HasColumnName("login_provider");
        builder.Property(user => user.ProviderKey).HasColumnName("provider_key");
        builder.Property(user => user.ProviderDisplayName).HasColumnName("provider_display_name");
        builder.Property(user => user.UserId).HasColumnName("user_id");
    }
}