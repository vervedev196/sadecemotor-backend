using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountCommunicationPermission : IEntity
{
    public Guid AccountCommunicationPermissionId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string? Email { get; protected set; }
    public bool EmailConsented { get; protected set; }
    public string? Phone { get; protected set; }
    public bool PhoneConsented { get; protected set; }
    public string? EmailTransactionId { get; protected set; }
    public string? PhoneTransactionId { get; protected set; }
    public bool Completed { get; protected set; }
    public DateTime CreatedUtc { get; protected set; }
    public DateTime? LastCheckedUtc { get; protected set; }
    
    public virtual Account Account { get; protected set; }

    private AccountCommunicationPermission()
    {
    }

    public AccountCommunicationPermission(Guid accountId, string? email, string? phone)
    {
        AccountCommunicationPermissionId = Guid.NewGuid();
        AccountId = accountId;
        Email = email;
        Phone = phone;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ConsentEmail(bool status)
    {
        EmailConsented = status;
    }

    public void ConsentPhone(bool status)
    {
        PhoneConsented = status;
    }

    public void ChangeEmailTransactionId(string transactionId)
    {
        EmailTransactionId = transactionId;
    }

    public void ChangePhoneTransactionId(string transactionId)
    {
        PhoneTransactionId = transactionId;
    }
    
    public void MarkAsCompleted()
    {
        Completed = true;
        LastCheckedUtc = DateTime.UtcNow;
    }
    
    public void MarkAsFailed()
    {
        Completed = false;
        LastCheckedUtc = DateTime.UtcNow;
    }
}