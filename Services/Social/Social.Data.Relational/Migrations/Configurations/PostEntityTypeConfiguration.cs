using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class PostEntityTypeConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.ToTable("posts");
        builder.Ignore(post => post.DomainEvents);
        builder.HasKey(post => post.PostId);
        
        builder.Property(post => post.PostId).HasColumnName("id");
        builder.Property(post => post.AccountId).HasColumnName("account_id");
        builder.Property(post => post.EventId).HasColumnName("event_id");
        builder.Property(post => post.Content).HasColumnName("content");
        builder.Property(post => post.FullName).HasColumnName("full_name");
        builder.Property(post => post.Username).HasColumnName("username");
        builder.Property(post => post.ProfilePicture).HasColumnName("profile_picture");
        builder.Property(post => post.ShareType).HasColumnName("share_type").HasConversion<EnumConverter<PostShareType>>();
        builder.Property(post => post.PostType).HasColumnName("post_type").HasConversion<EnumConverter<PostFilterType>>();
        builder.Property(post => post.TotalShares).HasColumnName("total_shares");
        
        builder.Property(post => post.CreatedBy).HasColumnName("created_by");
        builder.Property(post => post.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(post => post.ModifiedBy).HasColumnName("modified_by");
        builder.Property(post => post.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(post => post.DeletedBy).HasColumnName("deleted_by");
        builder.Property(post => post.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(post => !post.DeletedUtc.HasValue);
    }
}