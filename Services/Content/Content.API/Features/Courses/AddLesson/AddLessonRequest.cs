using Content.API.Data.ValueObjects;
using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Courses.AddLesson;

public class AddLessonRequest : IRequest
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
    public string VideoCode { get; set; }
    public Time Duration { get; set; }
    public int Order { get; set; }
    public LessonStatusType Status { get; set; }
    internal Guid CourseId { get; set; }
    internal string CreatedBy { get; set; }
}