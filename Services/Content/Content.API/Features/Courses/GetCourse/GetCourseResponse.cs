using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.Courses.GetCourse;

public class GetCourseResponse
{
    
    public Guid Id { get; set; }
    public CourseType CourseType { get; set; }
    public string? Url { get; set; }
    public bool IsFree { get; set; }
    public bool IsCertificated { get; set; }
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
    
    public GetCourseResponseGetCourseTrainerResponse Trainer { get; set; }
    public List<GetCourseResponseGetCourseResponseLesson> Lessons { get; set; }
    public List<GetCourseResponseGetCourseResponseAccount> Accounts { get; set; }
}

public class GetCourseResponseGetCourseTrainerResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? ImageUrl { get; set; }
}

public class GetCourseResponseGetCourseResponseLesson
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public Time? Duration { get; set; }
    public string ImageUrl { get; set; }
    public string VideoCode { get; set; }
    public int Order { get; set; }
    public LessonStatusType Status { get; set; }
}

public class GetCourseResponseGetCourseResponseAccount
{
    public Guid AccountId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int CompletionPercentage { get; set; }
}