using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class Post : Entity
{
    public Guid PostId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public Guid? EventId { get; protected set; }
    public string? Content { get; protected set; }
    public string? FullName { get; protected set; }
    public string? ProfilePicture { get; protected set; }
    public string? Username { get; protected set; }
    public PostShareType ShareType { get; protected set; }
    public PostFilterType PostType { get; protected set; }
    public int TotalShares { get; protected set; }

    public virtual ICollection<Comment>? Comments { get; protected set; }
    public virtual ICollection<PostCommunity>? PostCommunities { get; protected set; }
    public virtual ICollection<PostLike>? PostLikes { get; protected set; }
    public virtual ICollection<PostMedia>? PostMedias { get; protected set; }
    public virtual ClassifiedAdPost? ClassifiedAdPost { get; protected set; }
    public virtual RoutePost? RoutePost { get; protected set; }
    public virtual Event? Event { get; protected set; }

    private Post()
    {
    }

    public Post(Guid accountId, string? content, PostShareType shareType, string? fullName, string? profilePicture, string? username)
    {
        PostId = Guid.NewGuid();
        AccountId = accountId;
        Content = content;
        ShareType = shareType;
        FullName = fullName;
        ProfilePicture = profilePicture;
        Username = username;

        CreatedBy = fullName;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void ChangeAccountInformation(string? fullName, string? profilePicture, string? username)
    {
        FullName = fullName;
        ProfilePicture = profilePicture;
        Username = username;
        CreatedBy = fullName;
    }

    public void ChangePostType(PostFilterType postType)
    {
        PostType = postType;
    }

    public void ChangeEventId(Guid eventId)
    {
        EventId = eventId;
    }

    public void IncreaseTotalShares()
    {
        TotalShares += 1;
    }
}