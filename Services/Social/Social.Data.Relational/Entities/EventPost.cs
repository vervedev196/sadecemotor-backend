using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Social.Data.Relational.Entities;

public class EventPost : Entity
{
    public Guid EventPostId { get; protected set; }
    public Guid EventId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public string? Content { get; protected set; }
    public string? FullName { get; protected set; }
    public string? ProfilePicture { get; protected set; }
    public string? Username { get; protected set; }

    public virtual ICollection<PostMedia>? PostMedias { get; protected set; }
    public virtual ICollection<Comment>? Comments { get; protected set; }
    public virtual ICollection<PostLike>? PostLikes { get; protected set; }
    public virtual Event? Event { get; protected set; }

    private EventPost()
    {
    }

    public EventPost(Guid accountId, Guid eventId, string? content, string? fullName, string? profilePicture, string? username)
    {
        EventPostId = Guid.NewGuid();
        AccountId = accountId;
        EventId = eventId;
        Content = content;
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
    }
}