using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.GetAllByFilters;

public class GetAllFeedsByFilterResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string? Content { get; set; }
    public string? FullName { get; set; }
    public string? ProfilePicture { get; set; }
    public string? Username { get; set; }
    public bool HasLiked { get; set; }
    public int Likes { get; set; }
    public int TotalShares { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticPostShareType ShareType { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ElasticPostFilterType PostType { get; set; }

    public ClassifiedAdPost? ClassifiedAd { get; set; }
    public RoutePost? RoutePost { get; set; }
    public Event? Event { get; set; }
    [JsonIgnore] public List<PostLike>? PostLikes { get; set; }
    public int TotalComments { get; set; }
    public List<GetAllFeedsByFilterResponseComment>? Comments { get; set; }
    public List<PostCommunity>? PostCommunities { get; set; }
    public List<PostMedia>? PostMedia { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GetAllFeedsByFilterResponseComment
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string? FullName { get; set; }
    public string? ProfilePicture { get; set; }
    public string? Username { get; set; }
    public Guid? ParentCommentId { get; set; }
    public string Message { get; set; }
    public bool HasLiked { get; set; }
    public int Likes { get; set; }
    public List<GetAllFeedsByFilterResponseComment>? Comments { get; set; }
    [JsonIgnore] public List<CommentLike>? CommentLikes { get; set; }
    public DateTime CreatedAt { get; set; }
}