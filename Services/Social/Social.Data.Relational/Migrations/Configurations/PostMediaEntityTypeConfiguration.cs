using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class PostMediaEntityTypeConfiguration : IEntityTypeConfiguration<PostMedia>
{
    public void Configure(EntityTypeBuilder<PostMedia> builder)
    {
        builder.ToTable("post_medias");
        builder.HasKey(postMedia => postMedia.PostMediaId);

        builder.Property(postMedia => postMedia.PostMediaId).HasColumnName("id");
        builder.Property(postMedia => postMedia.PostId).HasColumnName("post_id");
        builder.Property(postMedia => postMedia.EventPostId).HasColumnName("event_post_id");
        builder.Property(postMedia => postMedia.Url).HasColumnName("url");
    }
}