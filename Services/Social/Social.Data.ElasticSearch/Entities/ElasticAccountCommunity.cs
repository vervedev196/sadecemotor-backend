using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class ElasticAccountCommunity : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [PropertyName("full_name")] public string AccountFullName { get; set; }
    [PropertyName("username")] public string? UserName { get; set; }
    [PropertyName("profile_picture")] public string? ProfilePictureUrl { get; set; }

    [Number(NumberType.Integer, Name = "acceptance_status")]
    public ElasticCommunityAcceptanceType AcceptanceStatus { get; set; }
}