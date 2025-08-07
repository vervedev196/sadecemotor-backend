using Content.API.Enums;

namespace Content.API.Features.Courses.Search;

public class SearchCourseResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Slug { get; set; }
    public CourseType Type { get; set; }
    public DateTime StartDate { get; set; }
    public CourseStatusType Status { get; set; }
    public SearchCourseTrainerResponse Trainer { get; set; }
}