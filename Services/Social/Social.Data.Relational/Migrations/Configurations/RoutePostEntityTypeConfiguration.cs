using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.EntityFramework.Converters;
using Social.Data.Relational.Entities;

namespace Social.Data.Relational.Migrations.Configurations;

public class RoutePostEntityTypeConfiguration : IEntityTypeConfiguration<RoutePost>
{
    public void Configure(EntityTypeBuilder<RoutePost> builder)
    {
        builder.ToTable("route_posts");
        builder.Ignore(routePost => routePost.DomainEvents);
        builder.HasKey(routePost => routePost.RoutePostId);
        
        builder.Property(routePost => routePost.RoutePostId).HasColumnName("id");
        builder.Property(routePost => routePost.PostId).HasColumnName("post_id");
        builder.Property(routePost => routePost.Distance).HasColumnName("distance");
        builder.Property(routePost => routePost.From).HasColumnName("from");
        builder.Property(routePost => routePost.To).HasColumnName("to");
        builder.Property(routePost => routePost.Date).HasColumnName("date").HasConversion<DateTimeConverter>();

        builder.Property(routePost => routePost.CreatedBy).HasColumnName("created_by");
        builder.Property(routePost => routePost.CreatedUtc).HasColumnName("created_at").HasConversion<DateTimeConverter>();
        builder.Property(routePost => routePost.ModifiedBy).HasColumnName("modified_by");
        builder.Property(routePost => routePost.ModifiedUtc).HasColumnName("modified_at").HasConversion<DateTimeConverter>();
        builder.Property(routePost => routePost.DeletedBy).HasColumnName("deleted_by");
        builder.Property(routePost => routePost.DeletedUtc).HasColumnName("deleted_at").HasConversion<DateTimeConverter>();
        
        builder.HasQueryFilter(routePost => !routePost.DeletedUtc.HasValue);
    }
}