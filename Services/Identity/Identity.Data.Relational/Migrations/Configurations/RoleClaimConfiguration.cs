using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class RoleClaimConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<Guid>>
{
    public void Configure(EntityTypeBuilder<IdentityRoleClaim<Guid>> builder)
    {
        builder.ToTable("role_claims");
        builder.HasKey(role => role.Id);
        
        builder.Property(role => role.Id).HasColumnName("id");
        builder.Property(role => role.RoleId).HasColumnName("role_id");
        builder.Property(role => role.ClaimType).HasColumnName("claim_type");
        builder.Property(role => role.ClaimValue).HasColumnName("claim_value");
    }
}