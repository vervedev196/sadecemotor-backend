using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Enums;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Marketplace.Data.Relational.Migrations.Configurations
{
    public class CompanyEntityTypeConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable("companies");
            builder.HasKey(company => company.CompanyId);

            builder.Property(company => company.CompanyId).HasColumnName("id");
            builder.Property(company => company.Name).HasColumnName("name");
            builder.Property(company => company.ImageUrl).HasColumnName("image_url");
            builder.Property(company => company.Address).HasColumnName("address");
            builder.Property(company => company.CityId).HasColumnName("city_id");
            builder.Property(company => company.TownId).HasColumnName("town_id");
            builder.Property(company => company.Longitude).HasColumnName("longitude");
            builder.Property(company => company.Latitude).HasColumnName("latitude");
            builder.Property(company => company.StatusType).HasColumnName("status_type").HasConversion<EnumConverter<StatusType>>();

            builder.Property(company => company.CreatedBy).HasColumnName("created_by");
            builder.Property(company => company.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
            builder.Property(company => company.ModifiedBy).HasColumnName("modified_by");
            builder.Property(company => company.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
            builder.Property(company => company.DeletedBy).HasColumnName("deleted_by");
            builder.Property(company => company.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

            builder.HasQueryFilter(company => !company.DeletedUtc.HasValue);
        }
    }
}
