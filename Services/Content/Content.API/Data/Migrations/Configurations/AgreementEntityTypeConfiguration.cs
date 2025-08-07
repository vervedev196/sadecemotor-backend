using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class AgreementEntityTypeConfiguration : IEntityTypeConfiguration<Agreement>
{
    public void Configure(EntityTypeBuilder<Agreement> builder)
    {
        builder.ToTable("agreements");
        builder.HasKey(blogCategory => blogCategory.AggrementId);

        builder.Property(blogCategory => blogCategory.AggrementId).HasColumnName("id");
        builder.Property(blogCategory => blogCategory.Title).HasColumnName("title");
        builder.Property(blogCategory => blogCategory.Slug).HasColumnName("slug");
        builder.Property(blogCategory => blogCategory.AgreementType).HasConversion<string>().HasColumnName("type");

        builder.Property(blogCategory => blogCategory.CreatedBy).HasColumnName("created_by");
        builder.Property(blogCategory => blogCategory.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogCategory => blogCategory.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogCategory => blogCategory.DeletedUtc == null);
    }
}