using Identity.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.BusinessAccounts.GetBusinessAccountsBySearchTerm;

public class GetBusinessAccountsBySearchTermResponse
{
    public Guid Id { get; set; }
    public string ImageUrl { get; set; }
    public string Name { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string IdentityNumber { get; set; }
    public bool AnyComplaint { get; set; }
    public int ActiveAdCount { get; set; }
    public string CommercialTitle { get; set; }
    public bool Active { get; set; }
    public string TaxNumber { get; set; }
    public string AgreementVersion { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType AccountType { get; set; }
    public string AccountPackageName { get; set; }
    public GenderType Gender { get; set; }
}