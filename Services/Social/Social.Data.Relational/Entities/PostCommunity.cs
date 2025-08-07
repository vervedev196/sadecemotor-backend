using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class PostCommunity : IEntity
{
    public Guid PostId { get; protected set; }
    public Guid CommunityId { get; protected set; }

    public virtual Post Post { get; protected set; }
    public virtual Community Community { get; protected set; }

    private PostCommunity()
    {
    }

    public PostCommunity(Guid postId, Guid communityId)
    {
        PostId = postId;
        CommunityId = communityId;
    }
}