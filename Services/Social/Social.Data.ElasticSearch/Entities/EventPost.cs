using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class EventPost : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [PropertyName("content")] public string? Content { get; set; }
    [PropertyName("full_name")] public string? FullName { get; set; }
    [Keyword(Name = "profile_picture")] public string? ProfilePicture { get; set; }
    [Keyword(Name = "username")] public string? Username { get; set; }
    
    [Nested(Name = "media")] public List<PostMedia>? PostMedias { get; set; }
    [Nested(Name = "likes")] public List<PostLike>? PostLikes { get; set; }
    [Nested(Name = "comments")] public List<Comment>? Comments { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedAt { get; set; }
}