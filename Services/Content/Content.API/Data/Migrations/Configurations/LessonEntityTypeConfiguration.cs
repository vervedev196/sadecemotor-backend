using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Content.API.Data.Migrations.Configurations;

public class LessonEntityTypeConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("lessons");
        builder.HasKey(lesson => lesson.LessonId);

        builder.Property(lesson => lesson.LessonId).HasColumnName("id");
        builder.Property(lesson => lesson.CourseId).HasColumnName("course_id");
        builder.Property(lesson => lesson.Title).HasColumnName("title");
        builder.Property(lesson => lesson.Description).HasColumnName("description");
        builder.Property(lesson => lesson.ImageUrl).HasColumnName("image_url");
        builder.Property(lesson => lesson.VideoCode).HasColumnName("video_code");
        builder.OwnsOne(course => course.Duration, duration =>
        {
            duration.Property(time => time.Hours).HasColumnName("duration_hours");
            duration.Property(time => time.Minutes).HasColumnName("duration_minutes");
            duration.Property(time => time.Seconds).HasColumnName("duration_seconds");
        });
        builder.Property(lesson => lesson.Order).HasColumnName("order");
        builder.Property(lesson => lesson.Status).HasColumnName("status");

        builder.Property(lesson => lesson.CreatedBy).HasColumnName("created_by");
        builder.Property(lesson => lesson.CreatedUtc).HasColumnName("created_at");
        builder.Property(lesson => lesson.ModifiedBy).HasColumnName("modified_by");
        builder.Property(lesson => lesson.ModifiedUtc).HasColumnName("modified_at");
        
        builder.HasQueryFilter(lesson => lesson.DeletedUtc == null);
    }
}