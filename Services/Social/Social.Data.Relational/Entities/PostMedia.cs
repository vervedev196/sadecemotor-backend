using SadeceMotor.Shared.Interfaces;

namespace Social.Data.Relational.Entities;

public class PostMedia : IEntity
{
    public Guid PostMediaId { get; protected set; }
    public Guid? PostId { get; protected set; }
    public Guid? EventPostId { get; protected set; }
    public string Url { get; protected set; }


    public virtual Post? Post { get; protected set; }
    public virtual EventPost? EventPost { get; protected set; }

    private PostMedia()
    {
    }

    public PostMedia(Guid? postId, Guid? eventPostId, string url)
    {
        PostMediaId = Guid.NewGuid();
        PostId = postId;
        EventPostId = eventPostId;
        Url = url;
    }
}