using Identity.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.GetById;

public class GetAccountByIdResponse
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? ProfileImageUrl { get; set; }
    public GenderType Gender { get; set; }
    public string? ProfileCoverImageUrl { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    public bool LockoutEnabled { get; set; }
    public DateTimeOffset? LockoutEnd { get; set; }
    public int AccessFailedCount { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType AccountType { get; set; }
    public string? Username { get; set; }
    public GetAccountByIdLocation Location { get; set; }
    public string? CommercialTitle { get; set; }
    public string? LandPhone { get; set; }
    public string? StoreName { get; set; }
    public string? StoreLogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public string AccountPackageName { get; set; }
    public int FreeClassifiedAdQuota { get; set; }
    public List<ClassifiedAdAcceleratePackage> AcceleratePackages { get; set; }
    public bool HasListing { get; set; }
    public int ActiveListings { get; set; }
    public int PassiveListings { get; set; }
    public bool CommunicationPermissionSms { get; set; }
    public bool CommunicationPermissionEmail { get; set; }
    public bool EidsStatus { get; set; }
    public BusinessAccountStatus? BusinessAccountStatus { get; set; }
    public List<string> Roles { get; set; }
}

public class GetAccountByIdLocation
{
    public Guid CityId { get; set; }
    public string City { get; set; }
    public Guid TownId { get; set; }
    public string Town { get; set; }
}

public class ClassifiedAdAcceleratePackage
{
    public Guid AcceleratePackageId { get; set; }
    public Guid ClassifiedAdId { get; set; }
    public string AcceleratePackageName { get; set; }
    public DateTime AcceleratePackegeEndTime { get; set; }
    public string AcceleratePackagePeriod { get; set; }
}