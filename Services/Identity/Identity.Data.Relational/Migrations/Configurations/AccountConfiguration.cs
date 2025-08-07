using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.Data.Relational.Migrations.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");
        builder.HasKey(acc => acc.Id);

        builder.Property(acc => acc.Id).HasColumnName("id");
        builder.Property(acc => acc.FirstName).HasColumnName("first_name");
        builder.Property(acc => acc.LastName).HasColumnName("last_name");
        builder.Property(acc => acc.UserName).HasColumnName("user_name");
        builder.Property(acc => acc.Gender).HasColumnName("gender").HasDefaultValue(GenderType.None).HasConversion<EnumConverter<GenderType>>();
        builder.Property(acc => acc.NormalizedUserName).HasColumnName("normalized_user_name");
        builder.Property(acc => acc.Email).HasColumnName("email");
        builder.Property(acc => acc.NormalizedEmail).HasColumnName("normalized_email");
        builder.Property(acc => acc.EmailConfirmed).HasColumnName("email_confirmed");
        builder.Property(acc => acc.AccountType).HasColumnName("type").HasDefaultValue(AccountType.Personal).HasConversion<EnumConverter<AccountType>>();
        builder.Property(acc => acc.ProfileImageUrl).HasColumnName("profile_image_url");
        builder.Property(acc => acc.ProfileCoverImageUrl).HasColumnName("profile_cover_image_url");
        builder.Property(acc => acc.PasswordHash).HasColumnName("password_hash");
        builder.Property(acc => acc.SecurityStamp).HasColumnName("security_stamp");
        builder.Property(acc => acc.ConcurrencyStamp).HasColumnName("concurrency_stamp");
        builder.Property(acc => acc.PhoneNumber).HasColumnName("phone_number");
        builder.Property(acc => acc.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
        builder.Property(acc => acc.TwoFactorEnabled).HasColumnName("two_factor_enabled");
        builder.Property(acc => acc.LockoutEnd).HasColumnName("lockout_end");
        builder.Property(acc => acc.LockoutEnabled).HasColumnName("lockout_enabled");
        builder.Property(acc => acc.AccessFailedCount).HasColumnName("access_failed_count");
        builder.Property(acc => acc.AgreementDate).HasColumnName("agreement_date").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.CommunicationPermissionDate).HasColumnName("communication_permission_date").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.CreatedBy).HasColumnName("created_by");
        builder.Property(acc => acc.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.ModifiedBy).HasColumnName("modified_by");
        builder.Property(acc => acc.DeleteReason).HasColumnName("delete_reason");
        builder.Property(acc => acc.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.DeletedBy).HasColumnName("deleted_by");
        builder.Property(acc => acc.EmailConfirmationToken).HasColumnName("email_confirmation_token");
        
        builder.Property(acc => acc.ActivationDate).HasColumnName("activated_at").HasConversion<DateTimeConverter>();
        builder.Property(acc => acc.IsActivated).HasColumnName("isActivated");

        builder.Property(acc => acc.BirthDate).HasColumnName("birth_date").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(acc => !acc.DeletedUtc.HasValue);
    }
}