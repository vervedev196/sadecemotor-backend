using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class ConversationMessageEntityTypeConfiguration : IEntityTypeConfiguration<ConversationMessage>
{
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        builder.ToTable("conversation_messages");
        builder.HasKey(conversation => conversation.ConversationMessageId);

        builder.Property(conversation => conversation.ConversationMessageId).HasColumnName("id");
        builder.Property(conversation => conversation.ConversationId).HasColumnName("conversation_id");
        builder.Property(conversation => conversation.FromAccountId).HasColumnName("from_account_id");
        builder.Property(conversation => conversation.ToAccountId).HasColumnName("to_account_id");
        builder.Property(conversation => conversation.Message).HasColumnName("message");
        builder.Property(conversation => conversation.Read).HasColumnName("read");
        builder.Property(conversation => conversation.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(conversation => conversation.ReadUtc).HasColumnName("read_at").HasConversion<DateTimeConverter>();
    }
}