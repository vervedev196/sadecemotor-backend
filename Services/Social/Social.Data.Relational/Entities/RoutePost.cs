using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Social.Data.Relational.Entities;

public class RoutePost : Entity
{
    public Guid RoutePostId { get; protected set; }
    public Guid PostId { get; protected set; }
    public string? Distance { get; protected set; }
    public string? From { get; protected set; }
    public string? To { get; protected set; }
    public DateTime Date { get; protected set; }

    public virtual Post Post { get; protected set; }
    
    private RoutePost()
    {
    }
    
    public RoutePost(Guid postId, string? distance, string? from, string? to, DateTime date, string createdBy)
    {
        RoutePostId = Guid.NewGuid();
        PostId = postId;
        Distance = distance;
        From = from;
        To = to;
        Date = date;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}