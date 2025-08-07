using Identity.Data.ElasticSearch.Abstractions;
using Nest;

namespace Identity.Data.ElasticSearch.Entities;

public class AccountActionLog : BaseEntity<string>
{
    [Keyword(Name = "request_url")] public string? RequestUrl { get; set; }
    [Keyword(Name = "connection_id")] public string? ConnectionId { get; set; }
    [PropertyName("request_method")] public string? RequestMethod { get; set; }
    [PropertyName("query_params")] public string? QueryParams { get; set; }
    [Keyword(Name = "client_ip")] public string? ClientIp { get; set; }
    [Date(Name = "request_time")] public DateTime? RequestTime { get; set; }
    [Number(Name = "response_status")] public int? ResponseStatus { get; set; }
    [PropertyName("user_agent")] public string? UserAgent { get; set; }
    [Keyword(Name = "account_id")] public string? AccountId { get; set; }
    [Boolean(Name = "is_authenticated")] public bool? IsAuthenticated { get; set; }
    [PropertyName("request_body")] public string? RequestBody { get; set; }
    [PropertyName("response_body")] public string? ResponseBody { get; set; }
    [Date(Name = "response_time")] public DateTime? ResponseTime { get; set; }
}