using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.AccountCourses;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.AccountCourses;

public class GetAccountCoursesRequestHandler(ICourseAccountRepository courseAccountRepository, IMapper mapper) : IRequestHandler<GetAccountCoursesRequest, Response<List<GetAccountCoursesResponse>>>
{
    public Task<Response<List<GetAccountCoursesResponse>>> Handle(GetAccountCoursesRequest request, CancellationToken cancellationToken)
    {
        var coursesSpecification = new GetCoursesByAccountSpecification(request.AccountId, request.CourseType, request.IsEnded, request.IsCertificated, "Course", "Course.CourseAccounts");
        var courses = courseAccountRepository.GetAll(coursesSpecification);

        var result = mapper.Map<List<GetAccountCoursesResponse>>(courses);
        var response =
            new Response<List<GetAccountCoursesResponse>>(result);
        return Task.FromResult(response);
    }
}