using System.Text.Json.Serialization;
using Content.API.Enums;
using MediatR;

namespace Content.API.Features.Courses.ChangeLessonStatus;

public class ChangeLessonStatusRequest : IRequest
{
    public LessonStatusType Status { get; set; }
    [JsonIgnore] public Guid LessonId { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
}