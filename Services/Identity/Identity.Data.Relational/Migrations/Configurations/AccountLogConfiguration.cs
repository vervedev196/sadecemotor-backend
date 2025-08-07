using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountLogConfiguration : IEntityTypeConfiguration<AccountLog>
{
    public void Configure(EntityTypeBuilder<AccountLog> builder)
    {
        builder.ToTable("account_logs");
        builder.HasKey(acc => acc.AccountLogId);
        
        builder.Property(acc => acc.AccountLogId).HasColumnName("id");
        builder.Property(acc => acc.AccountId).HasColumnName("account_id");
        builder.Property(acc => acc.Platform).HasColumnName("platform");
        builder.Property(acc => acc.ActionType).HasColumnName("action_type");
        builder.Property(acc => acc.DeviceType).HasColumnName("device_type");
        builder.Property(acc => acc.UserAgent).HasColumnName("user_agent");
        builder.Property(acc => acc.TimeStamp).HasColumnName("timestamp");
        builder.Property(acc => acc.Brand).HasColumnName("brand");
        builder.Property(acc => acc.Model).HasColumnName("model");
    }

}