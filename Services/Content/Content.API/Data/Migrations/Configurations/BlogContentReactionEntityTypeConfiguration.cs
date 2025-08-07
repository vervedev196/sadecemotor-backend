using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class BlogContentReactionEntityTypeConfiguration : IEntityTypeConfiguration<BlogContentReaction>
{
    public void Configure(EntityTypeBuilder<BlogContentReaction> builder)
    {
        builder.ToTable("blog_content_reactions");
        builder.HasKey(blogContent => blogContent.BlogContentReactionId);
        
        builder.Property(blogContent => blogContent.BlogContentReactionId).HasColumnName("id");
        builder.Property(blogContent => blogContent.BlogContentId).HasColumnName("blog_content_id");
        builder.Property(blogContent => blogContent.AccountId).HasColumnName("account_id");
        builder.Property(blogContent => blogContent.ReactionType).HasColumnName("reaction_type").HasConversion<EnumConverter<ContentReactionType>>();

        builder.Property(blogContent => blogContent.CreatedBy).HasColumnName("created_by");
        builder.Property(blogContent => blogContent.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(blogContent => blogContent.ModifiedBy).HasColumnName("modified_by");
        builder.Property(blogContent => blogContent.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(blogContent => blogContent.DeletedBy).HasColumnName("deleted_by");
        builder.Property(blogContent => blogContent.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(blogContent => blogContent.DeletedUtc == null);
    }
}