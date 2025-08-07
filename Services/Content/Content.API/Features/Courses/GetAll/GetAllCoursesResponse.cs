using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.Courses.GetAll;

public class GetAllCoursesResponse
{
    public Guid Id { get; set; }
    public CourseType Type { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFree { get; set; }
    public Time? TotalDuration { get; set; }
    public Money? Price { get; set; }
    public Money? DiscountedPrice { get; set; }
    public int TotalStudentCount { get; set; }
    public string? Location { get; set; }
    public string? Slug { get; set; }
    public DateTime? StartDate { get; set; }
    
    public GetAllCoursesTrainerResponse? Trainer { get; set; }
    public CourseType CourseType { get; set; }
    public bool IsCertificated { get; set; }
    public DateTime CreatedUtc { get; set; }
}

public class GetAllCoursesTrainerResponse
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? ImageUrl { get; set; }
}