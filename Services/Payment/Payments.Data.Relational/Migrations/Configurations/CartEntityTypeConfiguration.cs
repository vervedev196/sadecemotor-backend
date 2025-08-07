using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Payments.Data.Relational.Migrations.Configurations;

public class CartEntityTypeConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("carts");
        builder.Ignore(cart => cart.DomainEvents);
        builder.HasKey(cart => cart.CartId);

        builder.Property(cart => cart.CartId).HasColumnName("id");
        builder.Property(cart => cart.AccountId).HasColumnName("customer_id");
        builder.Property(cart => cart.ModuleItemId).HasColumnName("module_item_id");
        builder.Property(cart => cart.TransactionType).HasColumnName("transaction_type").HasConversion<EnumConverter<TransactionType>>();
        builder.Property(cart => cart.Amount).HasColumnName("amount");
        builder.Property(cart => cart.Currency).HasColumnName("currency");
        builder.Property(cart => cart.CreatedBy).HasColumnName("created_by");
        builder.Property(cart => cart.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(cart => cart.ModifiedBy).HasColumnName("modified_by");
        builder.Property(cart => cart.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
    }
}