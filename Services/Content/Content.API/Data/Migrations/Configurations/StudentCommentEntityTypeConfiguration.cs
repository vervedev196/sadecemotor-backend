using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Content.API.Data.Migrations.Configurations;

public class StudentCommentEntityTypeConfiguration : IEntityTypeConfiguration<StudentComment>
{
    public void Configure(EntityTypeBuilder<StudentComment> builder)
    {
        builder.ToTable("student_comments");
        builder.HasKey(comment => comment.StudentCommentId);

        builder.Property(comment => comment.StudentCommentId).HasColumnName("id");
        builder.Property(comment => comment.StudentFullName).HasColumnName("student_full_name");
        builder.Property(comment => comment.StudentTitle).HasColumnName("student_title");
        builder.Property(comment => comment.StudentImageUrl).HasColumnName("student_image_url");
        builder.Property(comment => comment.StarCount).HasColumnName("star_count");
        builder.Property(comment => comment.Comment).HasColumnName("comment");

        builder.Property(comment => comment.CreatedBy).HasColumnName("created_by");
        builder.Property(comment => comment.CreatedUtc).HasColumnName("created_at");
        builder.Property(comment => comment.ModifiedBy).HasColumnName("modified_by");
        builder.Property(comment => comment.ModifiedUtc).HasColumnName("modified_at");
        
        builder.HasQueryFilter(comment => comment.DeletedUtc == null);
    }
}