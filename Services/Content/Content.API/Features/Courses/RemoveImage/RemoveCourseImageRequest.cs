using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Courses.RemoveImage;

public class RemoveCourseImageRequest(Guid courseId, string modifiedBy) : IRequest
{
    [JsonIgnore] public Guid CourseId { get; set; } = courseId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}