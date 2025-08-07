using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class PostLikeEntityTypeConfiguration : IEntityTypeConfiguration<PostLike>
{
    public void Configure(EntityTypeBuilder<PostLike> builder)
    {
        builder.ToTable("post_likes");
        builder.HasKey(favorite => favorite.PostLikeId);

        builder.Property(favorite => favorite.PostLikeId).HasColumnName("id");
        builder.Property(favorite => favorite.AccountId).HasColumnName("account_id");
        builder.Property(favorite => favorite.PostId).HasColumnName("post_id");
        builder.Property(favorite => favorite.EventPostId).HasColumnName("event_post_id");
        builder.Property(favorite => favorite.LikeDate).HasColumnName("like_date");
    }
}