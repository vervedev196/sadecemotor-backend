using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MenuItemEntityTypeConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.ToTable("menu_items");
        builder.HasKey(menuItem => menuItem.MenuItemId);
        builder.HasIndex(menuItem => menuItem.MenuId);

        builder.Property(menuItem => menuItem.MenuItemId).HasColumnName("id");
        builder.Property(menuItem => menuItem.MenuId).HasColumnName("menu_id");
        builder.Property(menuItem => menuItem.RelatedData).HasColumnName("related_data")
            .HasConversion(new EnumToStringConverter<MenuItemRelatedDataType>());
        builder.Property(menuItem => menuItem.RelatedDataId).HasColumnName("related_data_id");
        builder.Property(menuItem => menuItem.Name).HasColumnName("name");
        builder.Property(menuItem => menuItem.Url).HasColumnName("url");
        builder.Property(menuItem => menuItem.ImageUrl).HasColumnName("image_url");
        builder.Property(menuItem => menuItem.RelationCount).HasColumnName("relation_count");

        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
    }
}