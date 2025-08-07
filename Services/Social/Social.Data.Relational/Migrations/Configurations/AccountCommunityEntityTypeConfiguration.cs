using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class AccountCommunityEntityTypeConfiguration : IEntityTypeConfiguration<AccountCommunity>
{
    public void Configure(EntityTypeBuilder<AccountCommunity> builder)
    {
        builder.ToTable("account_communities");
        builder.HasKey(accountCommunity => accountCommunity.AccountCommunityId);

        builder.Property(accountCommunity => accountCommunity.AccountCommunityId).HasColumnName("id");
        builder.Property(accountCommunity => accountCommunity.AccountId).HasColumnName("account_id");
        builder.Property(accountCommunity => accountCommunity.CommunityId).HasColumnName("community_id");
        builder.Property(accountCommunity => accountCommunity.AccountFullName).HasColumnName("full_name");
        builder.Property(accountCommunity => accountCommunity.AcceptanceStatus).HasColumnName("acceptance_status").HasConversion<EnumConverter<CommunityAcceptanceType>>();
        builder.Property(accountCommunity => accountCommunity.UserName).HasColumnName("user_name");
        builder.Property(accountCommunity => accountCommunity.ProfilePictureUrl).HasColumnName("profile_picture_url");
        
        builder.Property(accountCommunity => accountCommunity.DeletedBy).HasColumnName("deleted_by");
        builder.Property(accountCommunity => accountCommunity.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(accountCommunity => !accountCommunity.DeletedUtc.HasValue);
    }
}