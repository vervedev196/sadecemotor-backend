using Identity.Data.Relational.Enums;
using Identity.Data.Relational.ValueObjects;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Identity.API.Features.BusinessAccounts.GetById;

public class GetBusinessAccountByIdResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string UserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Name { get; set; }
    public string? CommercialTitle { get; set; }
    public string Phone { get; set; }
    public string? LandPhone { get; set; }
    public string Email { get; set; }
    public Guid? CityId { get; set; }
    public string CityName { get; set; }
    public Guid? TownId { get; set; }
    public string TownName { get; set; }
    public string Address { get; set; }
    public string? StoreName { get; set; }
    public string? StoreLogoUrl { get; set; }
    public string? StoreDescription { get; set; }
    public string AccountPackageName { get; set; }
    public GenderType Gender { get; set; }
    public string? IdentityNumber { get; set; }
    public string TaxNumber { get; set; }
    public string TaxAdministration { get; protected set; }
    public string? MersisNumber { get; protected set; }
    public string TaxCertificateUrl { get; set; }
    public string ComplianceCertificateUrl { get; set; }
    public string AuthorizedSignaturesUrl { get; set; }
    public string KepAddress { get; set; }
    public string AgreementVersion { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public BusinessAccountStatus Status { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public BusinessType Type { get; set; }

    public List<GetBusinessAccountByIdResponseAccountPackage> AccountPackages { get; set; }
}

public class GetBusinessAccountByIdResponseAccountPackage
{
    public Guid Id { get; set; }
    public string PackageName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid PaymentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public AccountPackageStatus Status { get; set; }
    public Money Price { get; set; }
}