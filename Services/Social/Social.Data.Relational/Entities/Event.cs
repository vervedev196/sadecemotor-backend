using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;

namespace Social.Data.Relational.Entities;

public class Event : Entity
{
    public Guid EventId { get; protected set; }
    public Guid OwnerId { get; protected set; }
    public string Title { get; protected set; }
    public string? Description { get; protected set; }
    public string? Location { get; protected set; }
    public string? Latitude { get; protected set; }
    public string? Longitude { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public string? CroppedImageUrl { get; protected set; } 
    public DateTime? StartDate { get; protected set; }
    public DateTime? EndDate { get; protected set; }
    public EventType Type { get; protected set; }

    public virtual ICollection<Post>? Posts { get; protected set; }
    public virtual ICollection<AccountEvent>? AccountEvents { get; protected set; }
    public virtual ICollection<EventPost>? EventPosts { get; protected set; }
    public string? CloseReason { get; protected set; }

    private Event()
    {
    }

    public Event(string title, string? description, string? location, string? imageUrl, DateTime? startDate, DateTime? endDate, string createdBy)
    {
        EventId = Guid.NewGuid();
        Title = title;
        Description = description;
        ImageUrl = imageUrl;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeType(EventType type)
    {
        Type = type;
    }

    public void ChangeOwner(Guid accountId)
    {
        OwnerId = accountId;
    }

    public void ChangeLocation(string? latitude, string? longitude)
    {
        Latitude = latitude;
        Longitude = longitude;
    }
    
    public void Update(string title, string? description, string? location, DateTime? startDate, DateTime? endDate, EventType type, string? latitude, string? longitude, string modifiedBy)
    {
        Title = title;
        Description = description;
        Location = location;
        StartDate = startDate;
        EndDate = endDate;
        Type = type;
        Latitude = latitude;
        Longitude = longitude;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void UpdateImageUrl(string? imageUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void UpdateCroppedImageUrl(string? croppedImageUrl, string modifiedBy)
    {
        CroppedImageUrl = croppedImageUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void Close(string? reason)
    {
        CloseReason = reason;
    }
    
    public void RemoveImage()
    {
        ImageUrl = null;
    }
}