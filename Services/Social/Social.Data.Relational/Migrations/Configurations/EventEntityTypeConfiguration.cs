using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Migrations.Configurations;

public class EventEntityTypeConfiguration : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events");
        builder.Ignore(@event => @event.DomainEvents);
        builder.HasKey(@event => @event.EventId);
        
        builder.Property(@event => @event.EventId).HasColumnName("id");
        builder.Property(@event => @event.OwnerId).HasColumnName("owner_id");
        builder.Property(@event => @event.Title).HasColumnName("title");
        builder.Property(@event => @event.Description).HasColumnName("description");
        builder.Property(@event => @event.Location).HasColumnName("location");
        builder.Property(@event => @event.Latitude).HasColumnName("latitude");
        builder.Property(@event => @event.Longitude).HasColumnName("longitude");
        builder.Property(@event => @event.ImageUrl).HasColumnName("image_url");
        builder.Property(@event => @event.StartDate).HasColumnName("start_date");
        builder.Property(@event => @event.EndDate).HasColumnName("end_date");
        builder.Property(@event => @event.Type).HasColumnName("type").HasConversion<EnumConverter<EventType>>();
        builder.Property(@event => @event.CloseReason).HasColumnName("close_reason");
        
        builder.Property(@event => @event.CreatedBy).HasColumnName("created_by");
        builder.Property(@event => @event.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(@event => @event.ModifiedBy).HasColumnName("modified_by");
        builder.Property(@event => @event.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(@event => @event.DeletedBy).HasColumnName("deleted_by");
        builder.Property(@event => @event.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(@event => !@event.DeletedUtc.HasValue);
    }
}