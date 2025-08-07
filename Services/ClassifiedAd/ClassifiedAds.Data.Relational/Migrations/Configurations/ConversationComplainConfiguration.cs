using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class ConversationComplainConfiguration : IEntityTypeConfiguration<ConversationComplain>
{
    public void Configure(EntityTypeBuilder<ConversationComplain> builder)
    {
        builder.ToTable("conversation_complains");
        builder.HasKey(complain => complain.ConversationComplainId);

        builder.Property(complain => complain.ConversationComplainId).HasColumnName("id");
        builder.Property(complain => complain.ConversationId).HasColumnName("conversation_id");
        builder.Property(complain => complain.ComplainerId).HasColumnName("complainer_id");
        builder.Property(complain => complain.Reason).HasColumnName("reason");
        builder.Property(complain => complain.ComplainedAt).HasColumnName("complained_at");
    }
}