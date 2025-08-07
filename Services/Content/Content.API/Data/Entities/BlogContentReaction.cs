using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class BlogContentReaction: Entity
{
    public Guid BlogContentReactionId { get; protected set; }
    public Guid BlogContentId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public ContentReactionType ReactionType { get; protected set; }
    
    private BlogContentReaction()
    {
    }

    public BlogContentReaction(Guid blogContentId, Guid accountId, ContentReactionType reactionType)
    {
        BlogContentReactionId = Guid.NewGuid();
        BlogContentId = blogContentId;
        AccountId = accountId;
        ReactionType = reactionType;
    }

    public void UpdateReaction(ContentReactionType reaction)
    {
        ReactionType = reaction;
    }
}
