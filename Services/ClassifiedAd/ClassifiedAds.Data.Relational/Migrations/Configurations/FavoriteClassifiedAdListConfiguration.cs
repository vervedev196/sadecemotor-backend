using ClassifiedAds.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class FavoriteClassifiedAdListConfiguration : IEntityTypeConfiguration<FavoriteClassifiedAdList>
{
    public void Configure(EntityTypeBuilder<FavoriteClassifiedAdList> builder)
    {
        builder.ToTable("favorite_classified_ad_lists");
        builder.Ignore(group => group.DomainEvents);
        builder.HasKey(group => group.FavoriteClassifiedAdListId);
        builder.HasIndex(group => group.AccountId);

        builder.Property(group => group.FavoriteClassifiedAdListId).HasColumnName("id");
        builder.Property(group => group.AccountId).HasColumnName("account_id");
        builder.Property(group => group.Name).HasColumnName("name");
        builder.Property(group => group.EmailNotification).HasColumnName("email_notification");
        builder.Property(group => group.SmsNotification).HasColumnName("sms_notification");
        
        builder.Property(group => group.CreatedBy).HasColumnName("created_by");
        builder.Property(group => group.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(group => group.ModifiedBy).HasColumnName("modified_by");
        builder.Property(group => group.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}