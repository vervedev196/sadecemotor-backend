using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Enums;

namespace Content.API.Data.Entities;

public class ContactForm : Entity
{
    public Guid ContactFormId { get; protected set; }
    public Guid? AccountId { get; protected set; }
    public AccountType? AccountType { get; protected set; }
    public string? Name { get; protected set; }
    public string? Surname { get; protected set; }
    public string? Email { get; protected set; }
    public string? Phone { get; protected set; }
    public string Title { get; protected set; }
    public string Description { get; protected set; }
    public DateTime ContactDate { get; protected set; }
    public ContactFormStatusType Status { get; protected set; }
    public ContactFormType Type { get; protected set; }

    private ContactForm()
    {
    }

    public ContactForm(Guid? accountId, AccountType? accountType, ContactFormType type, string? name, string? surname, string? email, string? phone, string title, string description)
    {
        ContactFormId = new Guid();

        AccountId = accountId;
        AccountType = accountType;
        Type = type;
        Name = name;
        Surname = surname;
        Email = email;
        Phone = phone;
        Title = title;
        Description = description;
        Status = ContactFormStatusType.Pending;

        CreatedBy = accountId != null ? accountId.ToString() : email;
        ContactDate = CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(ContactFormStatusType status, string modifiedBy)
    {
        Status = status;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}