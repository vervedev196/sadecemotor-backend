using Content.API.Data.ValueObjects;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Data.Entities;

public class Course : Entity
{
    public Guid CourseId { get; protected set; }
    public Guid TrainerId { get; protected set; }
    public CourseType CourseType { get; protected set; }
    
    public string? Url { get; protected set; }
    public bool IsCertificated { get; protected set; }
    public string Title { get; protected set; }
    public string Description { get; protected set; }
    public List<string> WhatWillYouLearn { get; protected set; }
    public string? ImageUrl { get; protected set; }
    public string VideoCode { get; protected set; }
    public Time? TotalDuration { get; protected set; }
    public string? Location { get; protected set; }
    public DateTime? StartDate { get; protected set; }
    public Money? Price { get; protected set; }
    public string? Slug { get; protected set; }
    public bool Highlight { get; protected set; }
    public Money? DiscountedPrice { get; protected set; }
    public CourseStatusType CourseStatus { get; protected set; }

    public Trainer Trainer { get; protected set; }
    public List<Lesson> Lessons { get; protected set; }
    public List<CourseAccount> CourseAccounts { get; protected set; }

    private Course()
    {
    }

    public Course(string title, string description, string location, Money price, Money? discountedPrice, Time totalDuration, bool isCertificated, CourseType courseType, string? url, Guid trainerId, DateTime? startDate, CourseStatusType courseStatus, string slug, bool highlight, List<string> whatWillYouLearn, string createdBy)
    {
        CourseId = Guid.NewGuid();
        Title = title;
        Description = description;
        IsCertificated = isCertificated;
        Location = location;
        Price = price;
        DiscountedPrice = discountedPrice;
        TotalDuration = totalDuration;
        CourseStatus = courseStatus;
        Slug = !string.IsNullOrEmpty(slug) ? slug : title.GenerateSlug();
        Highlight = highlight;
        CourseType = courseType;
        Url = url;
        TrainerId = trainerId;
        StartDate = startDate?.ToUniversalTime();
        WhatWillYouLearn = whatWillYouLearn == null ? new List<string>() : whatWillYouLearn;
        VideoCode = string.Empty;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void SetImageUrl(string imageUrl)
    {
        ImageUrl = imageUrl;
    }

    public void Update(string title, string description, CourseType courseType, string? url, bool isCertificated, Guid trainerId, string location, Time totalDuration, DateTime? startDate, List<string> whatWillYouLearn, Money price, Money? discountedPrice, CourseStatusType courseStatus, string slug, bool highlight, string imageUrl, string modifiedBy)
    {
        Title = title;
        Description = description;
        CourseType = courseType;
        Url = url;
        IsCertificated = isCertificated;
        TrainerId = trainerId;
        Location = location;
        Price = price;
        DiscountedPrice = discountedPrice;
        TotalDuration = totalDuration;
        CourseStatus = courseStatus;
        Slug = !string.IsNullOrEmpty(slug) ? slug : title.GenerateSlug();
        Highlight = highlight;
        TrainerId = trainerId;
        StartDate = startDate;
        WhatWillYouLearn = whatWillYouLearn == null ? new List<string>() : whatWillYouLearn;
        ImageUrl = imageUrl;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateImageUrl(string imageUrl, string modifiedBy)
    {
        ImageUrl = imageUrl;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdateVideoCode(string videoCode, string modifiedBy)
    {
        VideoCode = videoCode;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void UpdatePrices(Money price, Money discountedPrice, string modifiedBy)
    {
        Price = price;
        DiscountedPrice = discountedPrice;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetTotalDuration(Time totalDuration, string modifiedBy)
    {
        TotalDuration = totalDuration;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetCertificateStatus(bool isCertificated, string modifiedBy)
    {
        IsCertificated = isCertificated;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void SetLocation(string location, string modifiedBy)
    {
        Location = location;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void RemoveCourseImage(string modifiedBy)
    {
        ImageUrl = string.Empty;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}