using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Slider : Entity
{
    public Guid SliderId { get; protected set;}
    public SliderPosition SliderPosition { get; protected set; }
    public string Title { get; protected set; }
    public string ImageUrl { get; protected set; }
    public string MobileImageUrl { get; protected set; }
    public string? Url { get; protected set; }
    public int Order { get; protected set; }

    private Slider() {}

    public Slider (SliderPosition sliderPosition, string title, string imageUrl, string mobileImageUrl, string url, int order, string createdBy)
    {
        SliderId = Guid.NewGuid();
        SliderPosition = sliderPosition;
        Title = title;
        ImageUrl = imageUrl;
        MobileImageUrl = mobileImageUrl;
        Url = url;
        Order = order;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
    
    public void Update (SliderPosition sliderPosition, string title, string imageUrl, string mobileImageUrl, string url, int order, string modifiedBy)
    {
        SliderPosition = sliderPosition;
        Title = title;
        ImageUrl = imageUrl;
        MobileImageUrl = mobileImageUrl;
        Url = url;
        Order = order;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void Delete (string deletedBy)
    {
        DeletedBy = deletedBy;
        DeletedUtc = DateTime.UtcNow;
    }
}