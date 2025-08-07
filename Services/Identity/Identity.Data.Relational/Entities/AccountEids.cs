using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AccountEids : IEntity
{
    public Guid AccountEidsId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid EidsNumber { get; protected set; }
    public string FirstName { get; protected set; }
    public string LastName { get; protected set; }
    public string? PhoneNumer { get; protected set; }
    public DateTime CreatedUtc { get; protected set; }

    private AccountEids()
    {
    }

    public AccountEids(Guid accountId, Guid eidsNumber, string firstName, string lastName,string phoneNumer)
    {
        AccountEidsId = Guid.NewGuid();
        AccountId = accountId;
        EidsNumber = eidsNumber;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumer = phoneNumer;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(Guid eidsNumber, string firstName, string lastName)
    {
        EidsNumber = eidsNumber;
        FirstName = firstName;
        LastName = lastName;
    }
}