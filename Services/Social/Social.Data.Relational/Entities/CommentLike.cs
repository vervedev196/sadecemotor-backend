using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class CommentLike : IEntity
{
    public Guid CommentLikeId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid CommentId { get; protected set; }
    public DateTime LikeDate { get; protected set; }
    
    public virtual Comment Comment { get; protected set; }

    private CommentLike()
    {
    }

    public CommentLike(Guid accountId, Guid commentId)
    {
        CommentLikeId = Guid.NewGuid();
        AccountId = accountId;
        CommentId = commentId;
        LikeDate = DateTime.UtcNow;
    }
}