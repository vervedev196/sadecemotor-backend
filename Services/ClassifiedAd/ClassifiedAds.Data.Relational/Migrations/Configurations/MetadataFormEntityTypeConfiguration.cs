using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.ValueObjects;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataFormEntityTypeConfiguration : IEntityTypeConfiguration<MetadataForm>
{
    public void Configure(EntityTypeBuilder<MetadataForm> builder)
    {
        builder.ToTable("metadata_forms");
        builder.HasKey(metadata => metadata.MetadataFormId);
        builder.HasIndex(metadata => new { metadata.CategoryId, metadata.DeletedUtc }).HasFilter("deleted_at IS NULL");

        builder.Property(metadata => metadata.MetadataFormId).HasColumnName("id");
        builder.Property(metadata => metadata.MetadataTypeId).HasColumnName("metadata_type_id");
        builder.Property(metadata => metadata.CategoryId).HasColumnName("category_id");
        builder.Property(metadata => metadata.FormType).HasColumnName("form_type")
            .HasConversion<EnumConverter<MetadataFormType>>();
        builder.Property(metadata => metadata.ControlType).HasColumnName("control_type")
            .HasConversion<EnumConverter<ControlType>>();
        builder.Property(metadata => metadata.Order).HasColumnName("order");
        builder.Property(metadata => metadata.Label).HasColumnName("label");
        builder.Property(metadata => metadata.Placeholder).HasColumnName("placeholder");
        builder.Property(metadata => metadata.MultipleSelection).HasColumnName("multiple_selection");
        builder.Property(metadata => metadata.Mask).HasColumnName("mask");
        builder.Property(metadata => metadata.MaskType).HasColumnName("mask_type")
            .HasConversion<EnumConverter<MaskType>>();
        builder.Property(metadata => metadata.Required).HasColumnName("required");
        builder.Property(metadata => metadata.Filterable).HasColumnName("filterable");
        builder.Property(metadata => metadata.ValidationRules).HasColumnName("validation_rules").HasColumnType("jsonb")
            .HasConversion<JsonConverter<List<MetadataFormValidation>>>();
        
        builder.Property(metadata => metadata.CreatedBy).HasColumnName("created_by");
        builder.Property(metadata => metadata.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(metadata => metadata.ModifiedBy).HasColumnName("modified_by");
        builder.Property(metadata => metadata.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(metadata => metadata.DeletedBy).HasColumnName("deleted_by");
        builder.Property(metadata => metadata.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}