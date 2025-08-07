using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.AccountCourses;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetById;

public class GetCourseByIdRequestHandler(ICourseRepository courseRepository, ICourseAccountRepository courseAccountRepository, IMapper mapper) : IRequestHandler<GetCourseByIdRequest, Response<GetCourseByIdResponse>>
{
    public Task<Response<GetCourseByIdResponse>> Handle(GetCourseByIdRequest request, CancellationToken cancellationToken)
    {
        var courseSpecification = new GetCourseByIdSpecification(request.CourseId, request.Slug, "Trainer", "Lessons");
        var course = courseRepository.Get(courseSpecification);

        if (course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }

        var result = mapper.Map<GetCourseByIdResponse>(course);
        if (request.getAllLessons == false)
        {
            result.Lessons = result.Lessons?.Where(l => l.Status == LessonStatusType.Active).ToList();
        }
        result.Lessons = result.Lessons?.OrderBy(l => l.Order).ToList();
        
        if (request.AccountId.HasValue && request.AccountId != Guid.Empty)
        {
            var courseAccountSpecification = new GetCourseAccountSpecification(request.AccountId.Value, course.CourseId);
            var courseAccount = courseAccountRepository.Get(courseAccountSpecification);

            if (courseAccount != null)
            {
                result.CourseAccount = mapper.Map<CourseAccountResponse>(courseAccount);
            }
        }
        
        var response = new Response<GetCourseByIdResponse>(result);
        return Task.FromResult(response);
    }
}