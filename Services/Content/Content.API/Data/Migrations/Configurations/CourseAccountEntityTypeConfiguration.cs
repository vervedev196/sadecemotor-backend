using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class CourseAccountEntityTypeConfiguration : IEntityTypeConfiguration<CourseAccount>
{
    public void Configure(EntityTypeBuilder<CourseAccount> builder)
    {
        builder.ToTable("course_accounts");
        builder.HasKey(courseAccount => courseAccount.CourseAccountId);

        builder.Property(courseAccount => courseAccount.CourseAccountId).HasColumnName("id");
        builder.Property(courseAccount => courseAccount.CourseId).HasColumnName("course_id");
        builder.Property(courseAccount => courseAccount.AccountId).HasColumnName("account_id");
        builder.Property(courseAccount => courseAccount.StartDate).HasColumnName("start_date");
        builder.Property(courseAccount => courseAccount.EndDate).HasColumnName("end_date");
        builder.Property(courseAccount => courseAccount.IsCompleted).HasColumnName("is_completed");
        builder.Property(courseAccount => courseAccount.IsCertificated).HasColumnName("is_certificated");
        builder.OwnsOne(acc => acc.Price, price =>
        {
            price.Property(money => money.Currency).HasColumnName("price_currency");
            price.Property(money => money.Amount).HasColumnName("price_amount");
        });
        builder.Property(courseAccount => courseAccount.LastLessonId).HasColumnName("last_lesson_id");
        builder.OwnsOne(course => course.LastLessonTime, duration =>
        {
            duration.Property(time => time.Hours).HasColumnName("last_lesson_time_hours");
            duration.Property(time => time.Minutes).HasColumnName("last_lesson_time_minutes");
            duration.Property(time => time.Seconds).HasColumnName("last_lesson_time_seconds");
        });
        builder.Property(courseAccount => courseAccount.PaymentId).HasColumnName("payment_id");
        builder.Property(courseAccount => courseAccount.Status).HasColumnName("status").HasConversion<EnumConverter<CourseAccountStatusType>>();

        builder.Property(courseAccount => courseAccount.CreatedBy).HasColumnName("created_by");
        builder.Property(courseAccount => courseAccount.CreatedUtc).HasColumnName("created_at");
        builder.Property(courseAccount => courseAccount.ModifiedBy).HasColumnName("modified_by");
        builder.Property(courseAccount => courseAccount.ModifiedUtc).HasColumnName("modified_at");
        
        builder.HasQueryFilter(courseAccount => courseAccount.DeletedUtc == null);
    }
}