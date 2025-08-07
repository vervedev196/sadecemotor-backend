using Content.API.Data.ValueObjects;
using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Courses.UpdateLesson;

public class UpdateLessonRequest : IRequest
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
    public string VideoCode { get; set; }
    public Time Duration { get; set; }
    public int Order { get; set; }
    public LessonStatusType Status { get; set; }
    internal Guid LessonId { get; set; }
    internal string ModifiedBy { get; set; }
}