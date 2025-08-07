using Content.API.Data.Entities;
using Content.API.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace Content.API.Data.Migrations.Configurations;

public class AuthorApplicationEntityTypeConfiguration : IEntityTypeConfiguration<AuthorApplication>
{
    public void Configure(EntityTypeBuilder<AuthorApplication> builder)
    {
        builder.ToTable("author_application");
        builder.HasKey(authorApplication => authorApplication.AuthorApplicationId);

        builder.Property(authorApplication => authorApplication.AuthorApplicationId).HasColumnName("id");
        builder.Property(authorApplication => authorApplication.Email).HasColumnName("email");
        builder.Property(authorApplication => authorApplication.ApplicationDate).HasColumnName("application_date");
        builder.Property(authorApplication => authorApplication.Status).HasColumnName("status").HasConversion<EnumConverter<AuthorApplicationType>>();

        builder.Property(authorApplication => authorApplication.CreatedBy).HasColumnName("created_by");
        builder.Property(authorApplication => authorApplication.CreatedUtc).HasColumnName("created_at");
        builder.Property(authorApplication => authorApplication.ModifiedBy).HasColumnName("modified_by");
        builder.Property(authorApplication => authorApplication.ModifiedUtc).HasColumnName("modified_at");
        builder.Property(authorApplication => authorApplication.DeletedBy).HasColumnName("deleted_by");
        builder.Property(authorApplication => authorApplication.DeletedUtc).HasColumnName("deleted_at");
        
        builder.HasQueryFilter(authorApplication => authorApplication.DeletedUtc == null);
    }
}