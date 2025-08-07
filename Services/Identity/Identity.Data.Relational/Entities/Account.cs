using Identity.Data.Relational.Enums;
using Microsoft.AspNetCore.Identity;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class Account : IdentityUser<Guid>, IEntity, ISoftDelete
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public AccountType AccountType { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? ProfileCoverImageUrl { get; set; }
    public GenderType Gender { get; set; }
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = "System";

    public DateTime? ModifiedUtc { get; set; }
    public string? ModifiedBy { get; set; }

    public string? DeleteReason { get; set; }
    public DateTime? AgreementDate { get; set; }
    public DateTime? CommunicationPermissionDate { get; set; }
    public bool? IsActivated { get; protected set; }
    public DateTime? ActivationDate { get; protected set; }
    
    public DateTime? BirthDate { get; set; }
    
    public string? EmailConfirmationToken { get; set; }
    public virtual ICollection<AccountPackage> AccountPackages { get; protected set; }
    public virtual BusinessAccount BusinessAccount { get; protected set; }
    public virtual AccountEids AccountEids { get; protected set; }
    public virtual AccountCommunicationPermission AccountCommunicationPermission { get; protected set; }
    public virtual ICollection<AccountAttributes> AccountAttributes { get; protected set; }
    public string? DeletedBy { get; set; }
    public DateTime? DeletedUtc { get; set; }

    public void UpdateProfile(string firstName, string lastName, string email, string phone)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phone;
    }

    public void ChangeName(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public void ChangeGender(GenderType gender)
    {
        Gender = gender;
    }

    public void ChangeProfileImage(string imageUrl)
    {
        ProfileImageUrl = imageUrl;
    }

    public void RemoveProfileImage(string modifiedBy)
    {
        ProfileImageUrl = null;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeProfileCoverImage(string coverImageUrl)
    {
        ProfileCoverImageUrl = coverImageUrl;
    }

    public void RemoveProfileCoverImage(string modifiedBy)
    {
        ProfileCoverImageUrl = null;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateAccount(string firstName, string lastName, string userName, string email, string modifiedBy)
    {
        FirstName = firstName;
        LastName = lastName;
        UserName = userName;
        Email = email;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateAccount(string firstName, string lastName, string email, string phoneNumber, string userName,
        GenderType gender, string modifiedBy)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        UserName = userName;
        Gender = gender;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetEmailConfirmed(bool confirmed)
    {
        EmailConfirmed = confirmed;
    }

    public void SetPhoneNumberConfirmed(bool confirmed)
    {
        PhoneNumberConfirmed = confirmed;
    }

    public void Delete(string deletedBy, string deleteReason)
    {
        DeletedBy = deletedBy;
        DeleteReason = deleteReason;
        DeletedUtc = DateTime.UtcNow;
    }

    public void SetActivated()
    {
        IsActivated = true;
        ActivationDate = DateTime.UtcNow;
    }

    public void SetEmailConfirmationToken(string token)
    {
        EmailConfirmationToken = token;
    }
}