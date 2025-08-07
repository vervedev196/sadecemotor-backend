using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;
using Social.Data.Relational.ValueObjects;

namespace Social.Data.Relational.Migrations.Configurations;

public class CommunityEntityTypeConfiguration : IEntityTypeConfiguration<Community>
{
    public void Configure(EntityTypeBuilder<Community> builder)
    {
        builder.ToTable("communities");
        builder.Ignore(community => community.DomainEvents);
        builder.HasKey(community => community.CommunityId);

        builder.Property(community => community.CommunityId).HasColumnName("id");
        builder.Property(community => community.OwnerId).HasColumnName("owner_id");
        builder.Property(community => community.Name).HasColumnName("name");
        builder.Property(community => community.Description).HasColumnName("description");
        builder.Property(community => community.LogoUrl).HasColumnName("logo_url");
        builder.Property(community => community.CoverImageUrl).HasColumnName("cover_image_url");
        builder.Property(community => community.ImagePosition).HasColumnType("jsonb").HasColumnName("image_position").HasConversion<JsonConverter<ImagePosition>>();
        builder.Property(community => community.PrivacyType).HasColumnName("privacy_type").HasConversion<EnumConverter<CommunityPrivacyType>>();
        builder.Property(community => community.CloseReason).HasColumnName("close_reason");

        builder.Property(community => community.CreatedBy).HasColumnName("created_by");
        builder.Property(community => community.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(community => community.ModifiedBy).HasColumnName("modified_by");
        builder.Property(community => community.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(community => community.DeletedBy).HasColumnName("deleted_by");
        builder.Property(community => community.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(community => !community.DeletedUtc.HasValue);
    }
}