using Nest;
using Social.Data.ElasticSearch.Abstractions;
using Social.Data.ElasticSearch.Constants;

namespace Social.Data.ElasticSearch.Entities;

[ElasticsearchType(RelationName = EntityConstants.Post)]
public class Post : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [Keyword(Name = "event_id")] public Guid? EventId { get; set; }
    [PropertyName("content")] public string? Content { get; set; }
    [PropertyName("full_name")] public string? FullName { get; set; }
    [Keyword(Name = "profile_picture")] public string? ProfilePicture { get; set; }
    [Keyword(Name = "username")] public string? Username { get; set; }

    [Number(NumberType.Integer, Name = "share_type")]
    public ElasticPostShareType ShareType { get; set; }

    [Number(NumberType.Integer, Name = "post_type")]
    public ElasticPostFilterType PostType { get; set; }
    
    [Number(NumberType.Integer, Name = "total_shares")]
    public int TotalShares { get; set; }
    
    [Boolean(Name = "discoverable")] public bool Discoverable { get; set; }
    
    [Object(Name = "listing")] public ClassifiedAdPost? ClassifiedAd { get; set; }
    [Object(Name = "route")] public RoutePost? RoutePost { get; set; }
    [Object(Name = "event")] public Event? Event { get; set; }
    [Nested(Name = "likes")] public List<PostLike>? PostLikes { get; set; }
    [Nested(Name = "comments")] public List<Comment>? Comments { get; set; }
    [Nested(Name = "communities")] public List<PostCommunity>? PostCommunities { get; set; }
    [Nested(Name = "media")] public List<PostMedia>? PostMedia { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedAt { get; set; }
}