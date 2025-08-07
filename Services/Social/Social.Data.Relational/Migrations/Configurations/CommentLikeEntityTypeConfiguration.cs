using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class CommentLikeEntityTypeConfiguration : IEntityTypeConfiguration<CommentLike>
{
    public void Configure(EntityTypeBuilder<CommentLike> builder)
    {
        builder.ToTable("comment_likes");
        builder.HasKey(favorite => favorite.CommentLikeId);

        builder.Property(favorite => favorite.CommentLikeId).HasColumnName("id");
        builder.Property(favorite => favorite.AccountId).HasColumnName("account_id");
        builder.Property(favorite => favorite.CommentId).HasColumnName("comment_id");
        builder.Property(favorite => favorite.LikeDate).HasColumnName("like_date");
    }
}