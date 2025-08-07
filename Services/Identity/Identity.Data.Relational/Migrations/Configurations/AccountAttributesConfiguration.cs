using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountAttributesConfiguration : IEntityTypeConfiguration<AccountAttributes>
{
    public void Configure(EntityTypeBuilder<AccountAttributes> builder)
    {
        builder.ToTable("account_attributes");
        builder.HasKey(acc => acc.AccountAttributeId);
        
        builder.Property(user => user.AccountAttributeId).HasColumnName("id");
        builder.Property(user => user.AccountId).HasColumnName("account_id");
        builder.Property(user => user.Scope).HasColumnName("scope").HasConversion<EnumConverter<AccountAttributeScopes>>();
        builder.Property(user => user.Key).HasColumnName("key");
        builder.Property(user => user.ValueType).HasColumnName("value_type");
        builder.Property(user => user.Value).HasColumnName("value");

        builder.Property(aa => aa.AccountCustomerId).ValueGeneratedOnAdd();
    }
}