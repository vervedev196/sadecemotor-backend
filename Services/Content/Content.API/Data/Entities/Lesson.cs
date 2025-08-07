using Content.API.Data.ValueObjects;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Lesson : Entity
{
    public Guid LessonId { get; protected set; }
    public string Title { get; protected set; }
    public string Description { get; protected set; }
    public string ImageUrl { get; protected set; }
    public string VideoCode { get; protected set; }
    public Time Duration { get; protected set; }
    public int Order { get; protected set; }
    public Guid CourseId { get; protected set; }
    public LessonStatusType Status { get; protected set; }

    public virtual Course Course { get; protected set; }

    private Lesson()
    {
    }

    public Lesson(string title, string? description, string videoCode, Time duration, int order, Guid courseId, LessonStatusType status, string createdBy)
    {
        LessonId = Guid.NewGuid();
        Title = title;
        Description = description ?? string.Empty;
        VideoCode = videoCode;
        Order = order;
        Duration = duration;
        CourseId = courseId;
        Status = status;
        ImageUrl = string.Empty;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void SetImageUrl(string imageUrl)
    {
        ImageUrl = imageUrl;
    }
    
    public void Update(string title, string? description, string videoCode, Time duration, int order, LessonStatusType status, string modifiedBy)
    {
        Title = title;
        Description = description ?? Description;
        VideoCode = videoCode;
        Duration = duration;
        Status = status;
        Order = order;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateVideoCode(string videoCode, string modifiedBy)
    {
        VideoCode = videoCode;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateDuration(Time duration, string modifiedBy)
    {
        Duration = duration;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateOrder(int order, string modifiedBy)
    {
        Order = order;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeStatus(LessonStatusType status, string modifiedBy)
    {
        Status = status;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}