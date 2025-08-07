using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class ConversationComplainEntityTypeConfiguration : IEntityTypeConfiguration<ConversationComplain>
{
    public void Configure(EntityTypeBuilder<ConversationComplain> builder)
    {
        builder.ToTable("conversation_complains");
        builder.Ignore(complain => complain.DomainEvents);
        builder.HasKey(complain => complain.ConversationComplainId);
        
        builder.Property(complain => complain.ConversationComplainId).HasColumnName("id");
        builder.Property(complain => complain.ConversationId).HasColumnName("conversation_id");
        builder.Property(complain => complain.AccountId).HasColumnName("account_id");
        builder.Property(complain => complain.Reason).HasColumnName("reason");
        builder.Property(complain => complain.Status).HasColumnName("status").HasConversion<EnumConverter<ComplainStatusType>>();
        
        builder.Property(complain => complain.CreatedBy).HasColumnName("created_by");
        builder.Property(complain => complain.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(complain => complain.ModifiedBy).HasColumnName("modified_by");
        builder.Property(complain => complain.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(complain => complain.DeletedBy).HasColumnName("deleted_by");
        builder.Property(complain => complain.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(complain => !complain.DeletedUtc.HasValue);
    }
}