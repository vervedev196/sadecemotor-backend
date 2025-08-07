using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Start;

public class StartCourseRequest : IRequest<Response<StartCourseResponse>>
{
    [JsonIgnore]
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
    [JsonIgnore]
    public string ModifiedBy { get; set; }
}