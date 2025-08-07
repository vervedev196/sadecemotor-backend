using Content.API.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Search;

public class SearchCourseRequest : IRequest<PagedResponse<SearchCourseResponse>>
{
    public string? SearchTerm { get; set; }
    public CourseStatusType? Status { get; set; }
    public CourseType? CourseType { get; set; }
    public Guid? TrainerId { get; set; }
    public bool? IsCertificated { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}