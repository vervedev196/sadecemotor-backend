using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Social.Data.Relational.Entities;

public class Comment : Entity
{
    public Guid CommentId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string? FullName { get; protected set; }
    public string? ProfilePicture { get; protected set; }
    public string? Username { get; protected set; }
    public Guid? ParentCommentId { get; protected set; }
    public Guid? PostId { get; protected set; }
    public Guid? EventPostId { get; protected set; }
    public string Message { get; protected set; }

    public virtual Post? Post { get; protected set; }
    public virtual EventPost? EventPost { get; protected set; }
    public virtual Comment Parent { get; protected set; }
    public virtual ICollection<Comment> ChildComments { get; protected set; }
    public virtual ICollection<CommentLike> CommentLikes { get; protected set; }

    private Comment()
    {
    }

    public Comment(Guid accountId, Guid? postId, Guid? eventPostId, string message, string createdBy)
    {
        CommentId = Guid.NewGuid();
        AccountId = accountId;
        PostId = postId;
        EventPostId = eventPostId;
        Message = message;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public Comment(Guid accountId, Guid? postId, Guid? eventPostId, Guid? parentCommentId, string message, string createdBy)
        : this(accountId, postId, eventPostId, message, createdBy)
    {
        ParentCommentId = parentCommentId;
    }

    public void ChangeAccountInformation(string? fullName, string? profilePicture, string? username)
    {
        FullName = fullName;
        ProfilePicture = profilePicture;
        Username = username;
        CreatedBy = fullName;
    }
}