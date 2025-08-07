using System.ComponentModel;
using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using DateTimeConverter = SadeceMotor.Shared.EntityFramework.Converters.DateTimeConverter;

namespace Content.API.Data.Migrations.Configurations;

public class SliderEntityTypeConfiguration : IEntityTypeConfiguration<Slider>
{
    public void Configure(EntityTypeBuilder<Slider> builder)
    {
        builder.ToTable("sliders");
        builder.HasKey(slider => slider.SliderId);

        builder.Property(slider => slider.SliderId).HasColumnName("id");
        builder.Property(slider => slider.SliderPosition).HasColumnName("slider_position").HasConversion<EnumConverter<SliderPosition>>();
        builder.Property(slider => slider.Title).HasColumnName("title");
        builder.Property(slider => slider.ImageUrl).HasColumnName("image_url");
        builder.Property(slider => slider.MobileImageUrl).HasColumnName("mobile_image_url");
        builder.Property(slider => slider.Url).HasColumnName("url");
        builder.Property(slider => slider.Order).HasColumnName("order");

        builder.Property(slider => slider.CreatedBy).HasColumnName("created_by");
        builder.Property(slider => slider.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(slider => slider.ModifiedBy).HasColumnName("modified_by");
        builder.Property(slider => slider.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(slider => slider.DeletedUtc == null);
    }
}