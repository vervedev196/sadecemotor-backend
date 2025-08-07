using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class PostLike : IEntity
{
    public Guid PostLikeId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid? PostId { get; protected set; }
    public Guid? EventPostId { get; protected set; }
    public DateTime LikeDate { get; protected set; }
    
    public virtual Post? Post { get; protected set; }
    public virtual EventPost? EventPost { get; protected set; }

    private PostLike()
    {
    }

    public PostLike(Guid accountId, Guid? postId, Guid? eventPostId)
    {
        PostLikeId = Guid.NewGuid();
        AccountId = accountId;
        PostId = postId;
        EventPostId = eventPostId;
        LikeDate = DateTime.UtcNow;
    }
}