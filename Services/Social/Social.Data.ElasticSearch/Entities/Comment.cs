using Nest;
using Social.Data.ElasticSearch.Abstractions;

namespace Social.Data.ElasticSearch.Entities;

public class Comment : BaseEntity<Guid>
{
    [Keyword(Name = "account_id")] public Guid AccountId { get; set; }
    [PropertyName("full_name")] public string? FullName { get; set; }
    [Keyword(Name = "profile_picture")] public string? ProfilePicture { get; set; }
    [Keyword(Name = "username")] public string? Username { get; set; }
    [Keyword(Name = "parent_comment_id")] public Guid? ParentCommentId { get; set; }
    [Keyword(Name = "content")] public string Message { get; set; }
    [Nested(Name = "comments")] public List<Comment>? Comments { get; set; }
    [Nested(Name = "likes")] public List<CommentLike>? CommentLikes { get; set; }
    [Date(Name = "created_at")] public DateTime CreatedAt { get; set; }
}