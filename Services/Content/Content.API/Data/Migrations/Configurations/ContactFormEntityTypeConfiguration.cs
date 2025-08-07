using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using SadeceMotor.Shared.Enums;

namespace Content.API.Data.Migrations.Configurations;

public class ContactFormEntityTypeConfiguration : IEntityTypeConfiguration<ContactForm>
{
    public void Configure(EntityTypeBuilder<ContactForm> builder)
    {
        builder.ToTable("contact_form");
        builder.HasKey(form => form.ContactFormId);

        builder.Property(form => form.ContactFormId).HasColumnName("id");
        builder.Property(form => form.AccountId).HasColumnName("account_id");
        builder.Property(form => form.AccountType).HasColumnName("account_type").HasConversion<EnumConverter<AccountType>>();
        builder.Property(form => form.Title).HasColumnName("title");
        builder.Property(form => form.Description).HasColumnName("description");
        builder.Property(form => form.Email).HasColumnName("email");
        builder.Property(form => form.Phone).HasColumnName("phone");
        builder.Property(form => form.Name).HasColumnName("name");
        builder.Property(form => form.Surname).HasColumnName("surname");
        builder.Property(form => form.ContactDate).HasColumnName("contact_date").HasConversion<DateTimeConverter>();
        builder.Property(form => form.Status).HasColumnName("status").HasConversion<EnumConverter<ContactFormStatusType>>();
        builder.Property(form => form.Type).HasColumnName("form_type").HasConversion<EnumConverter<ContactFormType>>();

        builder.Property(form => form.CreatedBy).HasColumnName("created_by");
        builder.Property(form => form.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(form => form.ModifiedBy).HasColumnName("modified_by");
        builder.Property(form => form.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(form => form.DeletedBy).HasColumnName("deleted_by");
        builder.Property(form => form.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();

        builder.HasQueryFilter(form => !form.DeletedUtc.HasValue);
    }
}