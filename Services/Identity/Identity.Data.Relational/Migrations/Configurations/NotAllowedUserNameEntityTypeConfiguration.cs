using Identity.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Identity.Data.Relational.Migrations.Configurations
{
    public class NotAllowedUserNameEntityTypeConfiguration : IEntityTypeConfiguration<NotAllowedUserName>
    {
        public void Configure(EntityTypeBuilder<NotAllowedUserName> builder)
        {
            builder.ToTable("not_allowed_usernames");
            builder.HasKey(p => p.NotAllowedUserNameId);

            builder.Property(p => p.NotAllowedUserNameId).HasColumnName("id");
            builder.Property(p => p.UserName).HasColumnName("user_name");

            builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
            builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
            builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
            builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
            builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
            builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();

            builder.HasQueryFilter(del => !del.DeletedUtc.HasValue);
        }
    }

}
