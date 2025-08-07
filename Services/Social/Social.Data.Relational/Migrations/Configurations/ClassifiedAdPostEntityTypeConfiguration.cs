using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class ClassifiedAdPostEntityTypeConfiguration : IEntityTypeConfiguration<ClassifiedAdPost>
{
    public void Configure(EntityTypeBuilder<ClassifiedAdPost> builder)
    {
        builder.ToTable("classified_ad_posts");
        builder.Ignore(classifiedAdPost => classifiedAdPost.DomainEvents);
        builder.HasKey(classifiedAdPost => classifiedAdPost.ClassifiedAdPostId);
        
        builder.Property(classifiedAdPost => classifiedAdPost.ClassifiedAdPostId).HasColumnName("id");
        builder.Property(classifiedAdPost => classifiedAdPost.PostId).HasColumnName("post_id");
        builder.Property(classifiedAdPost => classifiedAdPost.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(classifiedAdPost => classifiedAdPost.Number).HasColumnName("classified_ad_number");
        builder.Property(classifiedAdPost => classifiedAdPost.Title).HasColumnName("title");
        builder.Property(classifiedAdPost => classifiedAdPost.Url).HasColumnName("url");
        builder.Property(classifiedAdPost => classifiedAdPost.Price).HasColumnName("price");
        builder.Property(classifiedAdPost => classifiedAdPost.Currency).HasColumnName("currency");
        builder.Property(classifiedAdPost => classifiedAdPost.Images).HasColumnType("jsonb").HasColumnName("images").HasConversion<JsonConverter<List<string>>>();
        builder.Property(classifiedAdPost => classifiedAdPost.Tags).HasColumnType("jsonb").HasColumnName("tags").HasConversion<JsonConverter<List<string>>>();
        
        builder.Property(classifiedAdPost => classifiedAdPost.CreatedBy).HasColumnName("created_by");
        builder.Property(classifiedAdPost => classifiedAdPost.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(classifiedAdPost => classifiedAdPost.ModifiedBy).HasColumnName("modified_by");
        builder.Property(classifiedAdPost => classifiedAdPost.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(classifiedAdPost => classifiedAdPost.DeletedBy).HasColumnName("deleted_by");
        builder.Property(classifiedAdPost => classifiedAdPost.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(classifiedAdPost => !classifiedAdPost.DeletedUtc.HasValue);
    }
}