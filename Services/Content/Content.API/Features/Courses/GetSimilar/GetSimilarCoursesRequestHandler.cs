using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.GetSimilar;

public class GetSimilarCoursesRequestHandler(ICourseRepository courseRepository, IMapper mapper)
    : IRequestHandler<GetSimilarCoursesRequest, PagedResponse<GetSimilarCoursesResponse>>
{
    public Task<PagedResponse<GetSimilarCoursesResponse>> Handle(GetSimilarCoursesRequest request,
        CancellationToken cancellationToken)
    {
        var courseSpecification = new GetCourseByIdSpecification(request.ReferenceCourseId);
        var referenceCourse = courseRepository.Get(courseSpecification);

        if (referenceCourse == null)
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);

        var specification = new GetSimilarCoursesSpecification(request.ReferenceCourseId, referenceCourse.CourseType,
            request.PageIndex - 1, request.PageSize, "CourseAccounts", "Trainer");
        var courses = courseRepository.GetAll(specification);
        var totalCount = courseRepository.Count(specification);
        var result = mapper.Map<List<GetSimilarCoursesResponse>>(courses);
        var response =
            new PagedResponse<GetSimilarCoursesResponse>(result, totalCount, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}