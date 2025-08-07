using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountRoleConfiguration : IEntityTypeConfiguration<IdentityUserRole<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
    {
        builder.ToTable("account_roles");
        builder.HasKey(user => user.UserId);

        builder.Property(user => user.UserId).HasColumnName("user_id");
        builder.Property(user => user.RoleId).HasColumnName("role_id");
        
        builder.HasKey(i => new {i.UserId, i.RoleId});
    }
}