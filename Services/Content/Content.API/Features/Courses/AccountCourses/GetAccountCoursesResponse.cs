using Content.API.Data.ValueObjects;
using Content.API.Enums;

namespace Content.API.Features.Courses.AccountCourses;

public class GetAccountCoursesResponse
{
    public Guid Id { get; set; }
    public CourseType Type { get; set; }
    public string Title { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFree { get; set; }
    public Time? TotalDuration { get; set; }
    public int TotalStudentCount { get; set; }
    public string? Location { get; set; }
    public DateTime? StartDate { get; set; }
    public Guid? LastLessonId { get; set; }
}