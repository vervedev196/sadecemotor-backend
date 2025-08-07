using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class BlogContentEntityTypeConfiguration : IEntityTypeConfiguration<BlogContent>
{
    public void Configure(EntityTypeBuilder<BlogContent> builder)
    {
        builder.ToTable("blog_content");
        builder.HasKey(blogContent => blogContent.BlogContentId);

        builder.Property(blogContent => blogContent.BlogContentId).HasColumnName("id");
        builder.Property(blogContent => blogContent.BlogCategoryId).HasColumnName("category_id");
        builder.Property(blogContent => blogContent.AuthorId).HasColumnName("author_id");
        builder.Property(blogContent => blogContent.ContentStatus).HasColumnName("status").HasConversion<EnumConverter<BlogContentStatusType>>();
        builder.Property(blogContent => blogContent.Title).HasColumnName("title");
        builder.Property(blogContent => blogContent.Body).HasColumnName("body");
        builder.Property(blogContent => blogContent.CoverImageUrl).HasColumnName("cover_image_url");
        builder.Property(blogContent => blogContent.ThumbnailImageUrl).HasColumnName("thumbnail_image_url");
        builder.Property(blogContent => blogContent.Slug).HasColumnName("slug");
        builder.Property(blogContent => blogContent.ReadingTime).HasColumnName("reading_time");
        builder.OwnsOne(blogContent => blogContent.Reaction, reaction =>
        {
            reaction.Property(r => r.Speedy).HasColumnName("reaction_speedy");
            reaction.Property(r => r.Passionate).HasColumnName("reaction_passionate");
            reaction.Property(r => r.Innovator).HasColumnName("reaction_innovator");
            reaction.Property(r => r.Cheerful).HasColumnName("reaction_cheerful");
        });
        builder.Property(blogContent => blogContent.ViewCount).HasColumnName("view_count");
        builder.Property(blogContent => blogContent.IsContentOfDay).HasColumnName("is_content_of_day");
        builder.Property(blogContent => blogContent.IsHighlight).HasColumnName("is_highlight");
        builder.Property(blogContent => blogContent.IsMainPageShow).HasColumnName("is_main_page_show");

        builder.Property(blogContent => blogContent.CreatedBy).HasColumnName("created_by");
        builder.Property(blogContent => blogContent.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogContent => blogContent.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogContent => blogContent.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogContent => blogContent.DeletedUtc == null);
    }
}