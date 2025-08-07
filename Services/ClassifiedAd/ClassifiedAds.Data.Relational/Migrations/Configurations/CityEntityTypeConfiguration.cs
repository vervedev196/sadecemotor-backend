using ClassifiedAds.Data.Relational.Constants;
using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class CityEntityTypeConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");
        builder.HasKey(city => city.CityId);
        
        builder.Property(city => city.CityId).HasColumnName("id");
        builder.Property(city => city.Name).HasColumnName("name");
        builder.Property(city => city.Slug).HasColumnName("slug");
        
        //builder.HasData(new City(MigrationConstants.CityIstanbul, "İstanbul", "istanbul"));
    }
}