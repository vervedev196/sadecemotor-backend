using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class TownEntityTypeConfiguration : IEntityTypeConfiguration<Town>
{
    public void Configure(EntityTypeBuilder<Town> builder)
    {
        builder.ToTable("towns");
        builder.HasKey(town => town.TownId);
        
        builder.Property(town => town.TownId).HasColumnName("id");
        builder.Property(town => town.CityId).HasColumnName("city_id");
        builder.Property(town => town.Name).HasColumnName("name");
        builder.Property(town => town.Slug).HasColumnName("slug");
    }
}