using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class ConversationEntityTypeConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");
        builder.HasKey(topic => topic.ConversationId);

        builder.Property(topic => topic.ConversationId).HasColumnName("id");
        builder.Property(topic => topic.FromAccountId).HasColumnName("from_account_id");
        builder.Property(topic => topic.FromUserName).HasColumnName("from_user_name");
        builder.Property(topic => topic.FromFullName).HasColumnName("from_full_name");
        builder.Property(topic => topic.FromImageUrl).HasColumnName("from_image_url");
        builder.Property(topic => topic.ToAccountId).HasColumnName("to_account_id");
        builder.Property(topic => topic.ToUserName).HasColumnName("to_user_name");
        builder.Property(topic => topic.ToFullName).HasColumnName("to_full_name");
        builder.Property(topic => topic.ToImageUrl).HasColumnName("to_image_url");
        
        builder.Property(topic => topic.LastActivityUtc).HasColumnName("last_activity_utc").HasConversion(new DateTimeConverter());
        builder.Property(topic => topic.FromLastDeletedUtc).HasColumnName("from_last_deleted_utc").HasConversion(new DateTimeConverter());
        builder.Property(topic => topic.ToLastDeletedUtc).HasColumnName("to_last_deleted_utc").HasConversion(new DateTimeConverter());
        builder.Property(topic => topic.ClosedUtc).HasColumnName("closed_utc").HasConversion(new DateTimeConverter());
        builder.Property(topic => topic.ClosedBy).HasColumnName("closed_by");
    }
}