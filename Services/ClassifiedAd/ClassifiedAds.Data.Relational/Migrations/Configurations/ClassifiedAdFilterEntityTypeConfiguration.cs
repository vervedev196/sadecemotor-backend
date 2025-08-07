using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdFilterEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdFilter>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdFilter> builder)
    {
        builder.ToTable("classified_ad_filters");
        builder.HasKey(filter => filter.ClassifiedAdFilterId);

        builder.Property(filter => filter.ClassifiedAdFilterId).HasColumnName("id");
        builder.Property(filter => filter.FilterType).HasColumnName("filter_type").HasConversion<EnumConverter<ClassifiedAdFilterType>>();
        builder.Property(filter => filter.Title).HasColumnName("title");
        builder.Property(filter => filter.Description).HasColumnName("description");
        builder.Property(filter => filter.Query).HasColumnName("query").HasConversion<JsonConverter<ClassifiedAdFilterQuery>>();

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}