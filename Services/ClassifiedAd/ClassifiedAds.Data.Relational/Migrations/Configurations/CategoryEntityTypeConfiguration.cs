using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class CategoryEntityTypeConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories");
        builder.HasKey(category => category.CategoryId);
        builder.HasIndex(category => category.CategoryType);
        builder.HasIndex(category => category.ParentCategoryId);

        builder.Property(category => category.CategoryId).HasColumnName("id");
        builder.Property(category => category.ParentCategoryId).HasColumnName("parent_category_id");
        builder.Property(category => category.Name).HasColumnName("name");
        builder.Property(category => category.ImageUrl).HasColumnName("image_url");
        builder.Property(category => category.BigCoverPhoto).HasColumnName("big_cover_photo");
        builder.Property(category => category.CategoryType).HasColumnName("category_type").HasConversion<EnumConverter<CategoryType>>();
        builder.Property(category => category.Order).HasColumnName("order");
        builder.Property(category => category.Slug).HasColumnName("slug");
        
        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}