using Content.API.Data.Entities;
using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.Courses.GetById;

public class GetCourseByIdResponse
{
    public Guid Id { get; set; }
    public CourseType CourseType { get; set; }
    public string? Url { get; set; }
    public bool IsFree { get; set; }
    public bool IsCertificated { get; set; }
    public bool IsPurchasable { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public List<string> WhatWillYouLearn { get; set; }
    public string ImageUrl { get; set; }
    public string VideoCode { get; set; }
    public Time? TotalDuration { get; set; }
    public string? Location { get; set; }
    public string Slug { get; set; }
    public DateTime? StartDate { get; set; }
    public Money Price { get; set; }
    public Money DiscountedPrice { get; set; }
    public bool Highlight { get; set; }
    public CourseStatusType Status { get; set; }
    
    public CourseAccountResponse CourseAccount { get; set; }
    public TrainerResponse Trainer { get; set; }
    public List<LessonResponse> Lessons { get; set; }
}

public class TrainerResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? ImageUrl { get; set; }
}

public class LessonResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public Time? Duration { get; set; }
    public string ImageUrl { get; set; }
    public string VideoCode { get; set; }
    public int Order { get; set; }
    public LessonStatusType Status { get; set; }
}

public class CourseAccountResponse
{
    public Guid Id { get; set; } 
    public bool IsCompleted { get; protected set; }
    public Guid? LastLessonId { get; protected set; }
    public Time? LastLessonTime { get; protected set; }
}