using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class AccountEvent : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [PropertyName("full_name")] public string FullName { get; set; }
    [PropertyName("username")] public string? Username { get; set; }
    [PropertyName("profile_picture")] public string? ProfilePicture { get; set; }
}