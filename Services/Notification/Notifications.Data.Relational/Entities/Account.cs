using SadeceMotor.Shared.Interfaces;

namespace Notifications.Data.Relational.Entities;

public class Account : IEntity
{
    public Guid AccountId { get; protected set; }
    public string? FirstName { get; protected set; }
    public string? LastName { get; protected set; }
    public string Email { get; protected set; }
    public string? PhoneNumber { get; protected set; }
    
    private Account()
    {
    }

    public Account(Guid accountId, string email, string firstName, string lastName, string phoneNumber)
    {
        AccountId = accountId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
    }

    public void Update(string email, string firstName, string lastName, string phoneNumber)
    {
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
    }
}