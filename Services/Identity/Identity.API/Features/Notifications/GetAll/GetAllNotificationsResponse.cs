using Identity.Data.Relational.ValueObjects;

namespace Identity.API.Features.Notifications.GetAll;

public class GetAllNotificationsResponse
{
    public string Title { get; set; }
    public GetAllNotificationsClassified? Listing { get; set; }
    public DateTime? OccurredOn { get; set; }
}

public class GetAllNotificationsClassified
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int ClassifiedAdNumber { get; set; }
    public Money? Before { get; set; }
    public Money? After { get; set; }
    public List<string>? Tags { get; set; }
    public string? Location { get; set; }
    public DateTime? ClassifiedAdCreatedAt { get; set; }
}