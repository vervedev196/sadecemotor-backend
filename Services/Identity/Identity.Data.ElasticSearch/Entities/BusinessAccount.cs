using Identity.Data.ElasticSearch.Abstractions;
using Nest;

namespace Identity.Data.ElasticSearch.Entities;

public class BusinessAccount : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [PropertyName("first_name")] public string FirstName { get; set; }
    [PropertyName("last_name")] public string LastName { get; set; }
    [PropertyName("email")] public string Email { get; set; }
    [Keyword(Name = "phone_number")] public string? PhoneNumber { get; set; }
    [Keyword(Name = "profile_image_url")] public string? ProfileImageUrl { get; set; }

    [PropertyName("name")] public string Name { get; set; }
    [PropertyName("commercial_title")] public string? CommercialTitle { get; set; }

    [Boolean(Name = "active")] public bool Active { get; set; }
    [Boolean(Name = "any_complaint")] public bool? AnyComplaint { get; set; }

    [Keyword(Name = "tax_number")] public string TaxNumber { get; set; }
    [PropertyName("agreement_version")] public string AgreementVersion { get; set; }
    [PropertyName("address")] public string Address { get; set; }
    [Keyword(Name = "identity_number")] public string? IdentityNumber { get; set; }

    [Number(NumberType.Integer, Name = "account_type")]
    public ElasticAccountType AccountType { get; set; }

    [Number(NumberType.Integer, Name = "active_ad_count")]
    public int? ActiveAdCount { get; set; }

    [Number(NumberType.Integer, Name = "gender")]
    public ElasticGenderType Gender { get; set; }

    [Number(NumberType.Integer, Name = "status")]
    public ElasticBusinessAccountStatusType Status { get; set; }

    [Nested(Name = "account_packages")] public List<AccountPackage>? AccountPackages { get; set; }
}