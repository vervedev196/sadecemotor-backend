using Identity.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.Accounts.GetMultipleAccountByIds;

public class GetMultipleAccountByIdsResponse
{
    public Guid AccountId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? ProfileImageUrl { get; set; }
    public GenderType Gender { get; set; }
    public string? ProfileCoverImageUrl { get; set; }
    public string? PhoneNumber { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType AccountType { get; set; }
    public string? Username { get; set; }
    public string? CommercialTitle { get; set; }
    public string? StoreName { get; set; }
    public string? StoreLogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}