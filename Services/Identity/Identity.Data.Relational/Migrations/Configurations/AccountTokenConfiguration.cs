using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountTokenConfiguration : IEntityTypeConfiguration<IdentityUserToken<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder)
    {
        builder.ToTable("account_tokens");
        builder.HasKey(user => user.UserId);

        builder.Property(user => user.UserId).HasColumnName("user_id");
        builder.Property(user => user.LoginProvider).HasColumnName("login_provider");
        builder.Property(user => user.Name).HasColumnName("name");
        builder.Property(user => user.Value).HasColumnName("value");
    }
}