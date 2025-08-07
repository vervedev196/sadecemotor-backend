using Content.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Content.API.Data.Migrations.Configurations;

public class TrainerEntityTypeConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.ToTable("trainers");
        builder.HasKey(trainer => trainer.TrainerId);

        builder.Property(trainer => trainer.TrainerId).HasColumnName("id");
        builder.Property(trainer => trainer.Title).HasColumnName("title");
        builder.Property(trainer => trainer.Name).HasColumnName("name");
        builder.Property(trainer => trainer.Surname).HasColumnName("surname");
        builder.Property(trainer => trainer.Email).HasColumnName("email");
        builder.Property(trainer => trainer.PhoneNumber).HasColumnName("phone_number");
        builder.Property(trainer => trainer.ImageUrl).HasColumnName("image_url");

        builder.Property(trainer => trainer.CreatedBy).HasColumnName("created_by");
        builder.Property(trainer => trainer.CreatedUtc).HasColumnName("created_at");
        builder.Property(trainer => trainer.ModifiedBy).HasColumnName("modified_by");
        builder.Property(trainer => trainer.ModifiedUtc).HasColumnName("modified_at");
        
        builder.HasQueryFilter(trainer => trainer.DeletedUtc == null);
    }
}