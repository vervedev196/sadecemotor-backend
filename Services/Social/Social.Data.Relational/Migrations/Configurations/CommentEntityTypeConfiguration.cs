using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class CommentEntityTypeConfiguration : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("comments");
        builder.Ignore(comment => comment.DomainEvents);
        builder.HasKey(comment => comment.CommentId);
        builder.HasIndex(comment => comment.ParentCommentId);

        builder.Property(comment => comment.CommentId).HasColumnName("id");
        builder.Property(comment => comment.AccountId).HasColumnName("account_id");
        builder.Property(comment => comment.ParentCommentId).HasColumnName("parent_comment_id");
        builder.Property(comment => comment.PostId).HasColumnName("post_id");
        builder.Property(comment => comment.EventPostId).HasColumnName("event_post_id");
        builder.Property(comment => comment.FullName).HasColumnName("full_name");
        builder.Property(comment => comment.Username).HasColumnName("username");
        builder.Property(comment => comment.ProfilePicture).HasColumnName("profile_picture");
        builder.Property(comment => comment.Message).HasColumnName("content");

        builder.Property(comment => comment.CreatedBy).HasColumnName("created_by");
        builder.Property(comment => comment.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(comment => comment.ModifiedBy).HasColumnName("modified_by");
        builder.Property(comment => comment.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(comment => comment.DeletedBy).HasColumnName("deleted_by");
        builder.Property(comment => comment.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();

        builder.HasOne(comment => comment.Parent)
            .WithMany(comment => comment.ChildComments)
            .HasForeignKey(comment => comment.ParentCommentId);
        
        builder.HasQueryFilter(comment => !comment.DeletedUtc.HasValue);
    }
}