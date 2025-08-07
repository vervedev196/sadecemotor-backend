using Content.API.Data.ValueObjects;
using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.AccountCourses;

public class GetAccountCoursesRequest : IRequest<Response<List<GetAccountCoursesResponse>>>
{
    internal Guid AccountId { get; set; }
    public List<CourseType>? CourseType { get; set; }
    public bool? IsCertificated { get; set; }
    public bool? IsEnded { get; set; }
}