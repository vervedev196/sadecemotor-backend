using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Marketplace.Data.Relational.Constants;
using Marketplace.Data.Relational.Entities;

namespace Marketplace.Data.Relational.Migrations.Configurations;

public class CityEntityTypeConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");
        builder.HasKey(city => city.CityId);
        
        builder.Property(city => city.CityId).HasColumnName("id");
        builder.Property(city => city.Name).HasColumnName("name");
        builder.Property(city => city.Slug).HasColumnName("slug");
    }
}