using Identity.Data.ElasticSearch.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Identity.API.Features.Accounts.Search;

public class SearchAccountsResponse
{
    public Guid Id { get; set; }
    public DateTime MembershipDate { get; set; }
    public string ImageUrl { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string UserName { get; set; }
    public string? PhoneNumber { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticAccountType AccountType { get; set; }

    public ElasticGenderType Gender { get; set; }
    public ElasticAccountStatusType Status { get; set; }
}