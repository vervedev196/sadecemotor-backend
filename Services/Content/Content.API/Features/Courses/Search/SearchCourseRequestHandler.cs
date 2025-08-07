using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Search;

public class SearchCourseRequestHandler(ICourseRepository courseRepository, IMapper mapper) : IRequestHandler<SearchCourseRequest, PagedResponse<SearchCourseResponse>>
{
    public Task<PagedResponse<SearchCourseResponse>> Handle(SearchCourseRequest request, CancellationToken cancellationToken)
    {
        var searchCoursesSpecification = new SearchCoursesSpecification(request.SearchTerm, request.CourseType, request.Status, request.TrainerId, request.IsCertificated, request.PageIndex - 1, request.PageSize, "Trainer");
        var courses = courseRepository.GetAll(searchCoursesSpecification);
        var count = courseRepository.Count(searchCoursesSpecification);

        var result = mapper.Map<List<SearchCourseResponse>>(courses);
        var response = new PagedResponse<SearchCourseResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}