using Newtonsoft.Json;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Events.GetPosts;

public class GetEventPostResponse
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string? Content { get; set; }
    public string? FullName { get; set; }
    public string? ProfilePicture { get; set; }
    public string? Username { get; set; }
    public bool HasLiked { get; set; }
    public int Likes { get; set; }

    public List<PostMedia>? PostMedias { get; set; }
    [JsonIgnore] public List<PostLike>? PostLikes { get; set; }
    public List<GetEventPostResponseComment>? Comments { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GetEventPostResponseComment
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
    public List<GetEventPostResponseComment>? Comments { get; set; }
    [JsonIgnore] public List<CommentLike>? CommentLikes { get; set; }
    public DateTime CreatedAt { get; set; }
}