using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payments.Data.Relational.Entities;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Payments.Data.Relational.Migrations.Configurations;

public class CartItemEntityTypeConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("cart_items");
        builder.Ignore(cartItem => cartItem.DomainEvents);
        builder.HasKey(cartItem => cartItem.CartItemId);

        builder.Property(cartItem => cartItem.CartItemId).HasColumnName("id");
        builder.Property(cartItem => cartItem.CartId).HasColumnName("cart_id");
        builder.Property(cartItem => cartItem.ItemId).HasColumnName("item_id");
        builder.Property(cartItem => cartItem.ItemName).HasColumnName("item_name");
        builder.Property(cartItem => cartItem.Quantity).HasColumnName("quantity");
        builder.Property(cartItem => cartItem.Amount).HasColumnName("amount");
        builder.Property(cartItem => cartItem.Currency).HasColumnName("currency");
        builder.Property(cartItem => cartItem.CreatedBy).HasColumnName("created_by");
        builder.Property(cartItem => cartItem.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(cartItem => cartItem.ModifiedBy).HasColumnName("modified_by");
        builder.Property(cartItem => cartItem.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
    }
}