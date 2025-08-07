using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class BlogCategoryEntityTypeConfiguration : IEntityTypeConfiguration<BlogCategory>
{
    public void Configure(EntityTypeBuilder<BlogCategory> builder)
    {
        builder.ToTable("blog_categories");
        builder.HasKey(blogCategory => blogCategory.BlogCategoryId);

        builder.Property(blogCategory => blogCategory.BlogCategoryId).HasColumnName("id");
        builder.Property(blogCategory => blogCategory.Name).HasColumnName("name");
        builder.Property(blogCategory => blogCategory.Slug).HasColumnName("slug");
        builder.Property(blogCategory => blogCategory.ParentBlogCategoryId).HasColumnName("parent_id");
        builder.Property(blogCategory => blogCategory.ImageUrl).HasColumnName("image_url");
        
        builder.Property(blogCategory => blogCategory.CreatedBy).HasColumnName("created_by");
        builder.Property(blogCategory => blogCategory.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogCategory => blogCategory.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogCategory => blogCategory.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogCategory => blogCategory.DeletedUtc == null);
    }
}