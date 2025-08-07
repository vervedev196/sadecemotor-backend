using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MessageEntityTypeConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");
        builder.Ignore(message => message.DomainEvents);
        builder.HasKey(message => message.MessageId);

        builder.Property(message => message.MessageId).HasColumnName("id");
        builder.Property(message => message.ConversationId).HasColumnName("conversation_id");
        builder.Property(message => message.SenderId).HasColumnName("sender_id");
        builder.Property(message => message.Body).HasColumnName("body");
        builder.Property(message => message.HasRead).HasColumnName("has_read");
        builder.Property(message => message.DeletedForAccountIds).HasColumnType("jsonb").HasColumnName("deleted_for_account_ids").HasConversion<JsonConverter<List<string>>>();
        
        builder.Property(message => message.CreatedBy).HasColumnName("created_by");
        builder.Property(message => message.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(message => message.ModifiedBy).HasColumnName("modified_by");
        builder.Property(message => message.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}