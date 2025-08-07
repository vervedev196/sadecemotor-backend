using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Trainer : Entity
{
    public Guid TrainerId { get; protected set; }
    public string Title { get; protected set; }
    public string Name { get; protected set; }
    public string Surname { get; protected set; }
    public string? Email { get; protected set; }
    public string? PhoneNumber { get; protected set; }
    public string? ImageUrl { get; protected set; }


    private Trainer()
    {
    }

    public Trainer(string title, string name, string surname, string email, string phoneNumber, string imageUrl, string createdBy)
    {
        TrainerId = Guid.NewGuid();
        Title = title;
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

    public void Update(string title, string name, string surname, string imageUrl, string phoneNumber, string email, string modifiedBy)
    {
        Title = title;
        Name = name;
        Surname = surname;
        ImageUrl = imageUrl;
        PhoneNumber = phoneNumber;
        Email = email;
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