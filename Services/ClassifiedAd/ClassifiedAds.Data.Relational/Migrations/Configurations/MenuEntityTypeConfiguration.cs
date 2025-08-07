using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MenuEntityTypeConfiguration : IEntityTypeConfiguration<Menu>
{
    public void Configure(EntityTypeBuilder<Menu> builder)
    {
        builder.ToTable("menus");
        builder.HasKey(menu => menu.MenuId);
        builder.HasIndex(menu => menu.MenuPosition);

        builder.Property(menu => menu.MenuId).HasColumnName("id");
        builder.Property(menu => menu.MenuModule).HasColumnName("menu_module")
            .HasConversion(new EnumToStringConverter<MenuModuleType>());
        builder.Property(menu => menu.MenuPosition).HasColumnName("menu_position")
            .HasConversion(new EnumToStringConverter<MenuPositionType>());
        builder.Property(menu => menu.Name).HasColumnName("name");
        builder.Property(menu => menu.Url).HasColumnName("url");
        builder.Property(menu => menu.ImageUrl).HasColumnName("image_url");
        builder.Property(menu => menu.Order).HasColumnName("order");

        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
    }
}