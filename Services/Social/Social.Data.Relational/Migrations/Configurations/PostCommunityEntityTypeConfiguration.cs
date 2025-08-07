using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class PostCommunityEntityTypeConfiguration : IEntityTypeConfiguration<PostCommunity>
{
    public void Configure(EntityTypeBuilder<PostCommunity> builder)
    {
        builder.ToTable("post_communities");
        builder.HasKey(postCommunity => new { postCommunity.PostId, postCommunity.CommunityId });
        
        builder.Property(postCommunity => postCommunity.PostId).HasColumnName("post_id");
        builder.Property(postCommunity => postCommunity.CommunityId).HasColumnName("community_id");
    }
}