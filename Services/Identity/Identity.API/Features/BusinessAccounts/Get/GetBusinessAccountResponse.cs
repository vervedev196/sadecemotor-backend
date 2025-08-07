using Identity.Data.Relational.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SadeceMotor.Shared.Enums;

namespace Identity.API.Features.BusinessAccounts.Get;

public class GetBusinessAccountResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string Name { get; set; }
    public string? CommercialTitle { get; set; }
    public string? StoreName { get; set; }
    public string? StoreLogoUrl { get; set; }
    public string? StoreDescription { get; set; }
    public BusinessType Type { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public AccountType AccountType { get; set; }
    public string AccountPackageName { get; set; }
    public BusinessAccountStatus BusinessAccountStatus { get; set; }
    public GenderType Gender { get; set; }
}