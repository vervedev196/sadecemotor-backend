using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Identity.Data.Relational.Migrations.Configurations
{
    public class ClaimEntityTypeConfiguration : IEntityTypeConfiguration<Claim>
    {
        public void Configure(EntityTypeBuilder<Claim> builder)
        {
            builder.ToTable("claims");
            builder.HasKey(p => p.ClaimId);

            builder.Property(p => p.ClaimId).HasColumnName("id");
            builder.Property(p => p.Name).HasColumnName("name");
            builder.Property(p => p.Value).HasColumnName("value");
            builder.Property(p => p.Description).HasColumnName("description");
        }
    }
}
