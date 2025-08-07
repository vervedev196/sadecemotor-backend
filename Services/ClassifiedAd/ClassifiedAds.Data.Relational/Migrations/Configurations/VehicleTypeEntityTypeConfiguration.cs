using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class VehicleTypeEntityTypeConfiguration : IEntityTypeConfiguration<VehicleType>
{
    public void Configure(EntityTypeBuilder<VehicleType> builder)
    {
        builder.ToTable("vehicle_types");
        builder.HasKey(type => type.VehicleTypeId);
        
        builder.Property(type => type.VehicleTypeId).HasColumnName("id");
        builder.Property(type => type.Name).HasColumnName("name");
        builder.Property(type => type.ImageUrl).HasColumnName("image_url");
    }
}