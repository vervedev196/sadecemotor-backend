using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class AlbumEntityTypeConfiguration : IEntityTypeConfiguration<Album>
{
    public void Configure(EntityTypeBuilder<Album> builder)
    {
        builder.ToTable("albums");
        builder.HasKey(album => album.AlbumId);

        builder.Property(album => album.AlbumId).HasColumnName("id");
        builder.Property(album => album.AccountId).HasColumnName("account_id");
        builder.Property(album => album.Name).HasColumnName("name");
        builder.Property(album => album.Brand).HasColumnName("brand");
        builder.Property(album => album.IsDefault).HasColumnName("is_default");
        
        builder.Property(album => album.CreatedBy).HasColumnName("created_by");
        builder.Property(album => album.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(album => album.ModifiedBy).HasColumnName("modified_by");
        builder.Property(album => album.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(album => album.DeletedBy).HasColumnName("deleted_by");
        builder.Property(album => album.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(album => !album.DeletedUtc.HasValue);
    }
}