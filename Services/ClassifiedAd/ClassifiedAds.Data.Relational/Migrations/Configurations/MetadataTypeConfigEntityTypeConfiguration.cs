using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class MetadataTypeConfigEntityTypeConfiguration : IEntityTypeConfiguration<MetadataTypeConfig>
{
    public void Configure(EntityTypeBuilder<MetadataTypeConfig> builder)
    {
        builder.ToTable("metadata_type_configs");
        builder.HasKey(metadataTypeConfig => metadataTypeConfig.MetadataTypeConfigId);
        builder.HasIndex(metadataTypeConfig => metadataTypeConfig.MetadataTypeId);

        builder.Property(metadataTypeConfig => metadataTypeConfig.MetadataTypeConfigId).HasColumnName("id");
        builder.Property(metadataTypeConfig => metadataTypeConfig.ConstantType).HasColumnName("constant_type").HasConversion<EnumConverter<MetadataConstantType>>();
        builder.Property(metadataTypeConfig => metadataTypeConfig.MetadataTypeId).HasColumnName("metadata_type_id");
        builder.Property(metadataTypeConfig => metadataTypeConfig.ShowInList).HasColumnName("show_in_list");
        builder.Property(metadataTypeConfig => metadataTypeConfig.Order).HasColumnName("order");

        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}