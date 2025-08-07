using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Person : Entity
{
    public Guid PersonId { get; protected set; }
    public string Title { get; protected set; }
    public string Name { get; protected set; }
    public string Surname { get; protected set; }
    public string? Email { get; protected set; }
    public string? PhoneNumber { get; protected set; }
    public string? ImageUrl { get; protected set; }
    
    
    private Person() { }
    
    public Person(string name, string surname, string email, string phoneNumber, string imageUrl, string createdBy)
    {
        PersonId = Guid.NewGuid();
        Name = name;
        Surname = surname;
        Email = email;
        PhoneNumber = phoneNumber;
        ImageUrl = imageUrl;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Update(string name, string surname, string modifiedBy)
    {
        Name = name;
        Surname = surname;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetImageUrl(string imageUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetPhoneNumber(string phoneNumber, string modifiedBy)
    {
        PhoneNumber = phoneNumber;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetEmail(string email, string modifiedBy)
    {
        Email = email;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}