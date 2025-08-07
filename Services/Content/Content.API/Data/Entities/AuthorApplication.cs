using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class AuthorApplication : Entity
{
    public Guid AuthorApplicationId { get; protected set; }
    public string Email { get; protected set; }
    public DateTime ApplicationDate { get; protected set; }
    public AuthorApplicationType Status { get; protected set; }

    private AuthorApplication()
    {
    }

    public AuthorApplication(string email)
    {
        Email = email;
        ApplicationDate = DateTime.UtcNow;
        CreatedBy = email;
        CreatedUtc = ApplicationDate;
        Status = AuthorApplicationType.Pending;
    }
    
    public void SetStatus(AuthorApplicationType status, string modifiedBy)
    {
        Status = status;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}