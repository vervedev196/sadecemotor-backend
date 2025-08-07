using Identity.Data.ElasticSearch.Abstractions;
using Nest;

namespace Identity.Data.ElasticSearch.Entities;

public class Account : BaseEntity<Guid>
{
    [Date(Name = "created_utc")] public DateTime CreatedUtc { get; set; }
    [PropertyName("first_name")] public string FirstName { get; set; }
    [PropertyName("last_name")] public string LastName { get; set; }
    [PropertyName("email")] public string? Email { get; set; }
    [PropertyName("user_name")] public string? UserName { get; set; }
    [Keyword(Name = "phone")] public string? Phone { get; set; }

    [Boolean(Name = "phone_number_confirmed")]
    public bool PhoneNumberConfirmed { get; set; }

    [Boolean(Name = "email_confirmed")] public bool EmailConfirmed { get; set; }
    [Keyword(Name = "profile_image_url")] public string? ProfileImageUrl { get; set; }
    
    [Date(Name = "birth_date")] public DateTime? BirthDate { get; set; }


    [Nested(Name = "account_packages")] public List<AccountPackage>? AccountPackages { get; set; }

    [Number(NumberType.Integer, Name = "gender")]
    public ElasticGenderType Gender { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticAccountStatusType Status { get; set; }

    [Number(NumberType.Integer, Name = "account_type")]
    public ElasticAccountType AccountType { get; set; }

    [Nested(Name = "accelerate_packages")] public List<AccountClassifiedAdAcceleratePackage>? AcceleratePackages { get; set; }
}

public enum ElasticAccountStatusType
{
    Draft,
    WaitingForApproval,
    Active,
    Inactive,
    Suspended,
    Closed
}