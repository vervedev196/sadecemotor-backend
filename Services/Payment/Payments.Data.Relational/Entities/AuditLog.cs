using Payments.Data.Relational.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Payments.Data.Relational.Entities;

public class AuditLog : IEntity
{
    public Guid AuditLogId { get; protected set; }
    public Guid PaymentId { get; protected set; }
    public AuditLogType Type { get; protected set; }
    public string? Request { get; protected set; }
    public string? Response { get; protected set; }
    public DateTime CreatedUtc { get; protected set; }
    public DateTime? ModifiedUtc { get; protected set; }

    private AuditLog()
    {
    }

    public AuditLog(Guid paymentId, AuditLogType type, string? request)
    {
        AuditLogId = Guid.NewGuid();
        CreatedUtc = DateTime.UtcNow;
        PaymentId = paymentId;
        Type = type;
        Request = request;
    }
    
    public void AddResponse(string response)
    {
        Response = response;
        ModifiedUtc = DateTime.UtcNow;
    }
}