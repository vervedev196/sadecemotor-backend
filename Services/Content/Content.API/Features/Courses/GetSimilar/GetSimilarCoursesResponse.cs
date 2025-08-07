using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.Courses.GetSimilar;

public class GetSimilarCoursesResponse
{
    public Guid Id { get; set; }
    public CourseType Type { get; set; }
    public string? Title { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFree { get; set; }
    public Time? TotalDuration { get; set; }
    public Money? Price { get; set; }
    public Money? DiscountedPrice { get; set; }
    public int TotalStudentCount { get; set; }
    public string? Location { get; set; }
    public string Slug { get; set; }
    public DateTime? StartDate { get; set; }
    
    public GetSimilarCoursesTrainerResponse? Trainer { get; set; }
}

public class GetSimilarCoursesTrainerResponse
{
    public string? Title { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? ImageUrl { get; set; }
}