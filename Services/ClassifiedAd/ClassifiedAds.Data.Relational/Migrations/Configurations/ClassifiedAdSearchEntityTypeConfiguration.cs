using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ClassifiedAdSearchEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdSearch>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdSearch> builder)
    {
        builder.ToTable("classified_ad_searchs");
        builder.HasKey(x => x.ClassifiedAdSearchId);

        builder.Property(x => x.AccountId).HasColumnName("account_id");
        builder.Property(x => x.SearchTerm).HasColumnName("search_term");
        builder.Property(x => x.SearchResponse).HasColumnName("search_response");

        
        
        builder.Property(x => x.SearchDate).HasColumnName("search_date").HasConversion<DateTimeConverter>();
    }
}