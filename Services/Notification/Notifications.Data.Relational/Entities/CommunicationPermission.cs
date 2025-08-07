using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Notifications.Data.Relational.Entities;

public class CommunicationPermission : Entity
{
    public Guid CommunicationPermissionId { get; protected set; }
    public CommunicationPermissionSourceType Source { get; protected set; }
    public Guid? SourceId { get; protected set; }
    public AccountType AccountType { get; protected set; }
    
    public string? Email { get; protected set; }
    public string? EmailTransactionId { get; protected set; }
    public bool? EmailConsented { get; protected set; }

    public string? PhoneNumber { get; protected set; }
    public string? PhoneNumberTransactionId { get; protected set; }
    public bool? PhoneNumberConsented { get; protected set; }

    public bool IsSent { get; protected set; }

    public DateTime? LastCheckedAt { get; protected set; }

    private CommunicationPermission()
    {
        
    }
    
    public CommunicationPermission(CommunicationPermissionSourceType sourceType, Guid sourceId, AccountType accountType = AccountType.Personal)
    {
        CommunicationPermissionId = Guid.NewGuid();
        Source = sourceType;
        SourceId = sourceId;
        AccountType = accountType;
        IsSent = false;
        CreatedUtc = DateTime.UtcNow;
    }

    public void SetEmail(string email, bool isConsented)
    {
        Email = email;
        EmailConsented = isConsented;
    }

    public void SetPhoneNumber(string phoneNumber, bool isConsented)
    {
        PhoneNumber = phoneNumber;
        PhoneNumberConsented = isConsented;
    }

    public void SetSent()
    {
        IsSent = true;
        LastCheckedAt = DateTime.UtcNow;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void MarkAsChecked()
    {
        LastCheckedAt = DateTime.UtcNow;
    }

    public void SetEmailTransaction(string emailTransactionId)
    {
        EmailTransactionId = emailTransactionId;
        SetSent();
    }

    public void SetPhoneNumberTransactionId(string phoneNumberTransactionId)
    {
        PhoneNumberTransactionId = phoneNumberTransactionId;
        SetSent();
    }

    public void SetEmailConsent(bool consent)
    {
        EmailConsented = consent;
        ResetSent();
    }

    public void SetPhoneConsent(bool consent)
    {
        PhoneNumberConsented = consent;
        ResetSent();
    }

    private void ResetSent()
    {
        IsSent = false;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void Delete()
    {
        DeletedUtc = DateTime.UtcNow;
    }
}