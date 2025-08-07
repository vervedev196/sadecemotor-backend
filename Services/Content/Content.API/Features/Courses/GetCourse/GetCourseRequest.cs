using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetCourse;

public class GetCourseRequest(Guid courseId) : IRequest<Response<GetCourseResponse>>
{
    public Guid CourseId { get; set; } = courseId;
}