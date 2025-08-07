using ClassifiedAds.Data.Relational.Entities;
using ClassifiedAds.Data.Relational.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;

namespace ClassifiedAds.Data.Relational.Migrations.Configurations;

public class DataImportEntityTypeConfiguration : IEntityTypeConfiguration<DataImport>
{
    public void Configure(EntityTypeBuilder<DataImport> builder)
    {
        builder.ToTable("data_imports");
        builder.HasKey(import => import.Id);
        
        builder.Property(import => import.Id).HasColumnName("id");
        builder.Property(import => import.FileName).HasColumnName("file_name");
        builder.Property(import => import.FileUrl).HasColumnName("file_url");
        builder.Property(import => import.Type).HasColumnName("type").HasConversion<EnumConverter<ImportType>>();
        builder.Property(import => import.Status).HasColumnName("status").HasConversion<EnumConverter<StatusType>>();
        builder.Property(import => import.StatusDescription).HasColumnName("status_description");
        builder.Property(import => import.OperationStartDate).HasColumnName("operation_start_date");
        builder.Property(import => import.OperationEndDate).HasColumnName("operation_end_date");
        
        builder.Property(x => x.CreatedBy).HasColumnName("created_by");
        builder.Property(x => x.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.ModifiedBy).HasColumnName("modified_by");
        builder.Property(x => x.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(x => x.DeletedBy).HasColumnName("deleted_by");
        builder.Property(x => x.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(q => q.DeletedUtc == null);
    }
}