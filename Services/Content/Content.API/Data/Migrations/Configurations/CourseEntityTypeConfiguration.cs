using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class CourseEntityTypeConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("courses");
        builder.HasKey(course => course.CourseId);

        builder.Property(course => course.CourseId).HasColumnName("id");
        builder.Property(course => course.TrainerId).HasColumnName("trainer_id");
        builder.Property(course => course.CourseType).HasColumnName("type").HasConversion<EnumConverter<CourseType>>();
        builder.Property(course => course.Url).HasColumnName("url");
        builder.Property(course => course.IsCertificated).HasColumnName("is_certificated");
        builder.Property(course => course.Title).HasColumnName("title");
        builder.Property(course => course.Description).HasColumnName("description");
        builder.Property(course => course.WhatWillYouLearn).HasColumnName("what_will_you_learn")
            .HasConversion<JsonConverter<List<string>>>();
        builder.Property(course => course.ImageUrl).HasColumnName("image_url");
        builder.Property(course => course.VideoCode).HasColumnName("video_code");
        builder.OwnsOne(course => course.TotalDuration, duration =>
        {
            duration.Property(time => time.Hours).HasColumnName("total_duration_hours");
            duration.Property(time => time.Minutes).HasColumnName("total_duration_minutes");
            duration.Property(time => time.Seconds).HasColumnName("total_duration_seconds");
        });
        builder.Property(course => course.Location).HasColumnName("location");
        builder.Property(course => course.StartDate).HasColumnName("start_date");
        builder.OwnsOne(acc => acc.Price, price =>
        {
            price.Property(money => money.Currency).HasColumnName("price_currency");
            price.Property(money => money.Amount).HasColumnName("price_amount");
        });
        builder.OwnsOne(acc => acc.DiscountedPrice, price =>
        {
            price.Property(money => money.Currency).HasColumnName("discounted_price_currency");
            price.Property(money => money.Amount).HasColumnName("discounted_price_amount");
        });
        builder.Property(course => course.CourseStatus).HasColumnName("status").HasConversion<EnumConverter<CourseStatusType>>();

        builder.Property(course => course.Slug).HasColumnName("slug");
        builder.Property(course => course.Highlight).HasColumnName("highlight");

        builder.Property(course => course.CreatedBy).HasColumnName("created_by");
        builder.Property(course => course.CreatedUtc).HasColumnName("created_at");
        builder.Property(course => course.ModifiedBy).HasColumnName("modified_by");
        builder.Property(course => course.ModifiedUtc).HasColumnName("modified_at");
        
        builder.HasQueryFilter(course => course.DeletedUtc == null);
    }
}