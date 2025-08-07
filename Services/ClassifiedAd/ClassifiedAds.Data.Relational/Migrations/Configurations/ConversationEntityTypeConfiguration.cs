using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ConversationEntityTypeConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("conversations");
        builder.Ignore(conversation => conversation.DomainEvents);
        builder.HasKey(conversation => conversation.ConversationId);
        builder.HasIndex(conversation => new { conversation.ClassifiedAdId, conversation.ClassifiedAdAccountId, conversation.FromId });
        
        builder.Property(conversation => conversation.ConversationId).HasColumnName("id");
        builder.Property(conversation => conversation.ClassifiedAdId).HasColumnName("classified_ad_id");
        builder.Property(conversation => conversation.ClassifiedAdAccountId).HasColumnName("classified_ad_account_id");
        builder.Property(conversation => conversation.FromId).HasColumnName("from_id");
        builder.Property(conversation => conversation.DeletedForAccountIds).HasColumnType("jsonb").HasColumnName("deleted_for_account_ids").HasConversion<JsonConverter<List<string>>>();

        builder.Property(conversation => conversation.CreatedBy).HasColumnName("created_by");
        builder.Property(conversation => conversation.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(conversation => conversation.ModifiedBy).HasColumnName("modified_by");
        builder.Property(conversation => conversation.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}