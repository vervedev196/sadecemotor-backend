using Marketplace.Data.Relational.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SadeceMotor.Shared.Models;

namespace Marketplace.Data.Relational.Migrations.Configurations;

public class OutgoingLogEntityTypeConfiguration : IEntityTypeConfiguration<OutgoingRequestLog>
{
    public void Configure(EntityTypeBuilder<OutgoingRequestLog> builder)
    {
        builder.ToTable("outgoing_request_logs");
        builder.HasKey(l => l.OutgoingRequestLogId);
        
        builder.Property(l => l.OutgoingRequestLogId).HasColumnName("id");
        builder.Property(l => l.HandlerName).HasColumnName("handler_name");
        builder.Property(l => l.Uri).HasColumnName("uri");
        builder.Property(l => l.Method).HasColumnName("method");
        builder.Property(l => l.RequestBody).HasColumnName("request_body");
        builder.Property(l => l.ResponseCode).HasColumnName("response_code");
        builder.Property(l => l.Duration).HasColumnName("duration");
        builder.Property(l => l.ResponseBody).HasColumnName("response_body");
        builder.Property(l => l.ErrorMessage).HasColumnName("error_message");
        builder.Property(l => l.ResponseHeaders).HasColumnName("response_headers");
        builder.Property(l => l.Username).HasColumnName("username");
    }
}