namespace Social.API.Features.Comments.Create;

public class CreatePostCommentResponse
{
    public Guid PostId { get; set; }
    public Guid CommentId { get; set; }
    public string Message { get; set; }
    public string? FullName { get; set; }
    public string? ProfilePicture { get; set; }
    public string? Username { get; set; }
    public DateTime CreatedAt { get; set; }
}