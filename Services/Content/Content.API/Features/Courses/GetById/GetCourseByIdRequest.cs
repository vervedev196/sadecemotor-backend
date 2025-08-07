using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetById;

public class GetCourseByIdRequest(Guid? accountId, Guid? courseId, string? slug, bool getAllLessons) : IRequest<Response<GetCourseByIdResponse>>
{
    public Guid? CourseId { get; } = courseId;
    public string? Slug { get; } = slug;
    public Guid? AccountId { get; } = accountId;
    public bool getAllLessons { get; } = getAllLessons;
}