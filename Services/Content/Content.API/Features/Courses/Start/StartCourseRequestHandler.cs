using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Start;

public class StartCourseRequestHandler(ICourseRepository courseRepository, ICourseAccountRepository courseAccountRepository) : IRequestHandler<StartCourseRequest, Response<StartCourseResponse>>
{
    public async Task<Response<StartCourseResponse>> Handle(StartCourseRequest request, CancellationToken cancellationToken)
    {
        var courseSpecification = new GetCourseByIdSpecification(request.CourseId);
        var course = courseRepository.Get(courseSpecification);
        
        if(course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }
        
        var courseAccount = new CourseAccount(request.CourseId, request.AccountId, course.DiscountedPrice ?? course.Price, CourseAccountStatusType.Active);
        courseAccount.SetStartDate(DateTime.UtcNow, request.ModifiedBy);
        courseAccountRepository.Add(courseAccount);
        await courseAccountRepository.SaveAsync(cancellationToken);
        
        var response = new Response<StartCourseResponse>(new StartCourseResponse { AccountCourseId = courseAccount.CourseAccountId });
        return response;
    }
}