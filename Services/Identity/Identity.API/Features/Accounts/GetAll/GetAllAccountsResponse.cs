using Identity.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.GetAll;

public class GetAllAccountsResponse
{
    public Guid Id { get; set; }
    public DateTime MembershipDate { get; set; }
    public string ImageUrl { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? PhoneNumber { get; set; }
    public bool PhoneNumberConfirmed { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType AccountType { get; set; }
    public string AccountPackageName { get; set; }
    public GenderType Gender { get; set; }
}
