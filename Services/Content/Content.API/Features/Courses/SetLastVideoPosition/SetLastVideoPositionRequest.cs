using Content.API.Data.ValueObjects;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Courses.SetLastVideoPosition;

public class SetLastVideoPositionRequest : IRequest
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    [JsonIgnore]
    public Guid CourseAccountId { get; set; }
    public Guid LessonId { get; set; }
    public Time Time { get; set; }
    [JsonIgnore]
    public string ModifiedBy { get; set; }
}