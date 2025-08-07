using Content.API.Enums;
using Content.API.Features.Newsletters.Unsubscribe;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Newsletter : Entity
{
    public Guid NewletterId { get; protected set; }
    public string Email { get; protected set; }
    public DateTime SubscriptionDate { get; protected set; }
    public bool IsSubscribed { get; protected set; }
    public NewsletterModuleType ModuleType { get; protected set; }
    
    public bool CommunicationPermission { get; set; }
    public string? EmailTransactionId { get; set; }
    public bool? IsSent { get; set; }
    public bool? IYSPermission { get; set; }
    
    public DateTime? LastCheckedUtc { get; set; }

    private Newsletter()
    {
    }

    public Newsletter(string email, bool communicationPermission, NewsletterModuleType moduleType)
    {
        Email = email;
        IsSubscribed = true;
        SubscriptionDate = DateTime.UtcNow;
        CommunicationPermission = communicationPermission;
        ModuleType = moduleType;
        CreatedBy = email;
        CreatedUtc = SubscriptionDate;
        IsSent = false;
    }

    public void Unsubscribe(string modifiedBy)
    {
        IsSubscribed = false;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Subscribe(string modifiedBy, bool communicationPermission)
    {
        IsSubscribed = true;
        CommunicationPermission = communicationPermission;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetTransaction(string emailTransactionId)
    {
        IsSent = true;
        IYSPermission = true;
        LastCheckedUtc = DateTime.UtcNow;
        EmailTransactionId = emailTransactionId;
    }

    public void MarkAsChecked()
    {
        LastCheckedUtc = DateTime.UtcNow;
    }

    public void MarkAsFailed()
    {
        LastCheckedUtc = DateTime.UtcNow;
        IYSPermission = false;
    }
}
