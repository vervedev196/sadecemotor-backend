using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class AlbumImageEntityTypeConfiguration : IEntityTypeConfiguration<AlbumImage>
{
    public void Configure(EntityTypeBuilder<AlbumImage> builder)
    {
        builder.ToTable("album_images");
        builder.HasKey(albumImage => albumImage.AlbumImageId);

        builder.Property(albumImage => albumImage.AlbumImageId).HasColumnName("id");
        builder.Property(albumImage => albumImage.AlbumId).HasColumnName("album_id");
        builder.Property(albumImage => albumImage.ImageUrl).HasColumnName("image_url");
        
        builder.Property(albumImage => albumImage.DeletedBy).HasColumnName("deleted_by");
        builder.Property(albumImage => albumImage.DeletedUtc).HasColumnName("deleted_utc").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(albumImage => !albumImage.DeletedUtc.HasValue);
    }
}