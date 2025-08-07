using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Content.API.Features.Courses.GetCourse;

public class GetCourseRequestHandler(ICourseRepository courseRepository, IMapper mapper) : IRequestHandler<GetCourseRequest, Response<GetCourseResponse>>
{
    public async Task<Response<GetCourseResponse>> Handle(GetCourseRequest request, CancellationToken cancellationToken)
    {
        var courseSpecification = new GetCourseByIdSpecification(request.CourseId, "Lessons", "CourseAccounts");
        var course = courseRepository.Get(courseSpecification);

        if (course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }

        var result = mapper.Map<GetCourseResponse>(course);
        await SetAccountValues(course, result);
        var response = new Response<GetCourseResponse>(result);
        return response;
    }


    public async Task SetAccountValues(Course course, GetCourseResponse response)
    {
        response.Accounts = new();
        
        var ids = course.CourseAccounts.Select(s => s.AccountId).ToList();
        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds(ids);

        var lessonList = course.Lessons.OrderBy(o => o.Order).Select(s => s.LessonId).ToList();
        foreach (var ca in course.CourseAccounts)
        {
            var account = accounts.Accounts.FirstOrDefault(a => a.AccountId == ca.AccountId.ToString());
            if (account != null)
            {
                response.Accounts.Add(new GetCourseResponseGetCourseResponseAccount()
                {
                    AccountId = ca.AccountId,
                    FirstName = account.FirstName,
                    LastName = account.LastName,
                    CompletionPercentage = ca.LastLessonId != null ? Convert.ToInt32(((double)(lessonList.IndexOf(ca.LastLessonId.Value) + 1) / lessonList.Count) * 100) : 0
                });
            }
        }
    }
}