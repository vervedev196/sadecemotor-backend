using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class FriendshipEntityTypeConfiguration : IEntityTypeConfiguration<Friendship>
{
    public void Configure(EntityTypeBuilder<Friendship> builder)
    {
        builder.ToTable("friendships");
        builder.HasKey(friendship => friendship.FriendshipId);
        
        builder.Property(friendship => friendship.FriendshipId).HasColumnName("id");
        builder.Property(friendship => friendship.FromAccountId).HasColumnName("from");
        builder.Property(friendship => friendship.FromFullName).HasColumnName("from_full_name");
        builder.Property(friendship => friendship.FromProfilePicture).HasColumnName("from_profile_picture");
        builder.Property(friendship => friendship.FromUserName).HasColumnName("from_user_name");
        builder.Property(friendship => friendship.ToAccountId).HasColumnName("to");
        builder.Property(friendship => friendship.ToFullName).HasColumnName("to_full_name");
        builder.Property(friendship => friendship.ToProfilePicture).HasColumnName("to_profile_picture");
        builder.Property(friendship => friendship.ToUserName).HasColumnName("to_user_name");
        builder.Property(friendship => friendship.Status).HasColumnName("status").HasConversion<EnumConverter<FriendshipStatus>>();
        builder.Property(friendship => friendship.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
    }
}